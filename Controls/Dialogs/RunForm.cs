using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using DataStructures;
using System.Threading;
using System.Runtime.InteropServices;
using DataStructures.Database;
using DataStructures.Timing;

namespace WordGenerator
{
    public partial class RunForm : Form, DataStructures.Timing.SoftwareClockSubscriber
    {

        private DataStructures.Timing.ComputerClockSoftwareClockProvider softwareClockProvider;
        private DataStructures.Timing.NetworkClockProvider networkClockProvider;

        private SequenceData runningSequence = null;

        int repeatCount = 1;
        private CancellationTokenSource runCancellation = new CancellationTokenSource();

        bool isIdle = false;
        DateTime runStartTime;


        // this enum should enumerate the steps that should happen in sequence
        private enum RunFormStatus { Inactive, StartingRun, Running, FinishedRun, ClosableOnly };
        private RunFormStatus runFormStatus;

        private DateTime formCreationTime;

        private bool hasBeenActivated = false;

        public enum RunType
        {
            /// <summary>
            /// Run iteration #0 only.
            /// </summary>
            Run_Iteration_Zero,
            /// <summary>
            /// Run current iteration # only.
            /// </summary>
            Run_Current_Iteration,
            /// <summary>
            /// Run through the list of iteration #s in order.
            /// </summary>
            Run_Full_List,
            /// <summary>
            /// Run through the remaining list of iteration #s in order, starting with the current iteration #.
            /// </summary>
            Run_Continue_List,
            /// <summary>
            /// Runs the the full list, in random iteration order.
            /// </summary>
            Run_Random_Order_List
        }
        private RunType runType = RunType.Run_Iteration_Zero;

        private bool runRepeat;

        private bool errorDetected;

        public bool ErrorDetected
        {
            get { return errorDetected; }
            set
            {
                bool temp = (errorDetected != value);
                errorDetected = value;
                if (temp)
                    updateErrorDisplay();
            }
        }


        private void updateErrorDisplay()
        {
            Action updateDisplayAction = () =>
            {
                if (errorDetected)
                {
                    textBox1.BackColor = Color.Red;
                }
                else
                {
                    textBox1.BackColor = this.BackColor;
                }
            };

            Invoke(updateDisplayAction);
        }

        private void setStatus(RunFormStatus status)
        {
            if (this.InvokeRequired)
            {
                Action<RunFormStatus> callback = setStatus;
                this.Invoke(callback, new object[] { status });
            }
            else
            {
                runFormStatus = status;

                switch (runFormStatus)
                {
                    case RunFormStatus.Inactive:
                        stopButton.Enabled = false;
                        closeButton.Enabled = false;
                        progressBar.Enabled = false;
                        runAgainButton.Enabled = false;
                        abortAfterThis.Enabled = false;
                        break;

                    case RunFormStatus.StartingRun:
                        stopButton.Enabled = true;
                        closeButton.Enabled = false;
                        progressBar.Enabled = false;
                        runAgainButton.Enabled = false;
                        abortAfterThis.Enabled = true;
                        break;

                    case RunFormStatus.FinishedRun:
                        stopButton.Enabled = false;
                        closeButton.Enabled = true;
                        progressBar.Enabled = false;
                        if ((this.runType == RunType.Run_Iteration_Zero || this.runType == RunType.Run_Current_Iteration) && !isIdle)
                        {
                            runAgainButton.Enabled = true;
                        }
                        abortAfterThis.Enabled = false;
                        if (userAborted && this.isBackgroundRunform)
                        {
                            this.Close();
                        }
                        break;

                    case RunFormStatus.Running:
                        stopButton.Enabled = true;
                        closeButton.Enabled = false;
                        progressBar.Enabled = true;
                        runAgainButton.Enabled = false;
                        abortAfterThis.Enabled = true;
                        break;

                    case RunFormStatus.ClosableOnly:
                        stopButton.Enabled = false;
                        closeButton.Enabled = true;
                        progressBar.Enabled = false;
                        runAgainButton.Enabled = false;
                        abortAfterThis.Enabled = false;
                        break;
                }
            }
        }

        private Dictionary<int, Button> hotkeyButtons;

        public RunForm(SequenceData sequenceToRun)
        {
            this.runningSequence = sequenceToRun;
            if (WordGenerator.MainClientForm.instance.studentEdition)
            {
                MessageBox.Show("Your Cicero Professional Edition (C) License expired on March 31. You are now running a temporary 24 hour STUDENT EDITION license. Please see http://web.mit.edu/~akeshet/www/Cicero/apr1.html for license renewal information.", "License expired -- temporary STUDENT EDITION license.");
            }

            // Supress hotkeys in main form when this form is runnings. This will be cleared when the run form closes.
            WordGenerator.MainClientForm.instance.suppressHotkeys = true;

            InitializeComponent();
            runFormStatus = RunFormStatus.Inactive;
            formCreationTime = DateTime.Now;

            // hotkey registration
            hotkeyButtons = new Dictionary<int, Button>();


            // fortune cookie
            if (WordGenerator.MainClientForm.instance.fortunes != null)
            {
                List<string> forts = WordGenerator.MainClientForm.instance.fortunes;
                Random rand = new Random();
                fortuneCookieLabel.Text = forts[rand.Next(forts.Count - 1)];
            }



        }

        private void registerAllHotkeys()
        {
            // Abort button
            RegisterHotKey(Handle, hotkeyButtons.Count, KeyModifiers.None, Keys.A);
            hotkeyButtons.Add(hotkeyButtons.Count, stopButton);

            RegisterHotKey(Handle, hotkeyButtons.Count, KeyModifiers.None, Keys.Escape);
            hotkeyButtons.Add(hotkeyButtons.Count, stopButton);

            // Run button (2 hotkeys)

            RegisterHotKey(Handle, hotkeyButtons.Count, KeyModifiers.None, Keys.R);
            hotkeyButtons.Add(hotkeyButtons.Count, runAgainButton);

            RegisterHotKey(Handle, hotkeyButtons.Count, KeyModifiers.None, Keys.F9);
            hotkeyButtons.Add(hotkeyButtons.Count, runAgainButton);

            // Close button

            RegisterHotKey(Handle, hotkeyButtons.Count, KeyModifiers.None, Keys.C);
            hotkeyButtons.Add(hotkeyButtons.Count, closeButton);

            RegisterHotKey(Handle, hotkeyButtons.Count, KeyModifiers.None, Keys.Space);
            hotkeyButtons.Add(hotkeyButtons.Count, closeButton);
        }

        private void unregisterAllHotkeys()
        {
            foreach (int id in hotkeyButtons.Keys)
            {
                UnregisterHotKey(Handle, id);
            }
            hotkeyButtons.Clear();
        }

        public RunForm(SequenceData sequenceToRun, RunType runType, bool runRepeat)
            : this(sequenceToRun)
        {
            this.runType = runType;
            this.runRepeat = runRepeat;
            if (runType == RunType.Run_Full_List || runType == RunType.Run_Continue_List)
                runRepeat = false;

            if (runType != RunType.Run_Current_Iteration && runType != RunType.Run_Iteration_Zero)
                abortAfterThis.Visible = true;


            if (runRepeat)
                abortAfterThis.Visible = true;
        }

        public RunForm(SequenceData sequenceToRun, RunType runType, bool runRepeat, bool isCameraSaving)
            : this(sequenceToRun)
        {
            this.runType = runType;

            this.savingWarning.Visible = !isCameraSaving;

            runningSequence.AISaved = isCameraSaving;

            this.runRepeat = runRepeat;

            if (runType == RunType.Run_Full_List || runType == RunType.Run_Continue_List)
                runRepeat = false;

            if (runType != RunType.Run_Current_Iteration && runType != RunType.Run_Iteration_Zero)
                abortAfterThis.Visible = true;


            if (runRepeat)
                abortAfterThis.Visible = true;
        }

        public void addMessageLogText(object sender, MessageEvent e)
        {


            if (this.InvokeRequired)
            {
                EventHandler<MessageEvent> ev = addMessageLogText;
                this.BeginInvoke(ev, new object[] { sender, e });
            }
            else
            {

                WordGenerator.MainClientForm.instance.handleMessageEvent(sender, e);
                MessageEvent message = (MessageEvent)e;
                if (!this.IsDisposed)
                {
                    this.textBox1.AppendText(message.MyTime.ToString() + " " + message.ToString() + "\r\n");
                }
            }
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);

            /// bugfix: Before using hasBeenActivated, runs would get repeated if you switched to a different
            /// window and then switched back to the run window
            if (!hasBeenActivated)
            {
                hasBeenActivated = true;
                startRun();
            }


        }


        public void updateTitleBar(bool calibrationShot)
        {
            Action updateBar = () =>
            {
                if (!calibrationShot)
                {
                    string title;
                    if (this.isBackgroundRunform)
                        title = "Background loop running...";
                    else
                    {
                        title = "Running iteration ";
                        switch (runType)
                        {
                            case RunType.Run_Iteration_Zero:
                                title += "0.";
                                break;
                            case RunType.Run_Current_Iteration:
                                title += runningSequence.ListIterationNumber.ToString() + ".";
                                break;
                            case RunType.Run_Full_List:
                                title += runningSequence.ListIterationNumber.ToString() + "/" + (runningSequence.Lists.iterationsCount() - 1) + ".";
                                break;
                            case RunType.Run_Continue_List:
                                title += runningSequence.ListIterationNumber.ToString() + "/" + (runningSequence.Lists.iterationsCount() - 1) + ".";
                                break;
                            case RunType.Run_Random_Order_List:
                                title += runningSequence.ListIterationNumber.ToString() + "/" + (runningSequence.Lists.iterationsCount() - 1) + " (random run #" + random_order_run_iteration_number + ").";
                                break;
                        }

                        if (runRepeat)
                            title += " Repeat #" + repeatCount;
                    }
                    this.Text = title;
                }
                else
                    this.Text = "Running calibration shot.";
            };

            BeginInvoke(updateBar);
        }

        private void startRun()
        {
            // start run! woo hoo!
            // do it async so as not to block the UI thread.
            if (runCancellation.IsCancellationRequested)
            {
                runCancellation.Dispose();
                runCancellation = new CancellationTokenSource();
            }

            if (!runningSequence.Lists.ListLocked)
            {
                if (runningSequence != Storage.sequenceData)
                {
                    addMessageLogText(this, new MessageEvent("Cannot lock the lists of a background-running sequence or a calibration shot. Aborting."));
                    setStatus(RunFormStatus.FinishedRun);
                    return;
                }

                addMessageLogText(this, new MessageEvent("Lists not locked, attempting to lock them..."));

                WordGenerator.MainClientForm.instance.variablesEditor.tryLockLists();

                if (!runningSequence.Lists.ListLocked)
                {
                    addMessageLogText(this, new MessageEvent("Unable to lock lists. Aborting run. See the Variables tab."));

                    setStatus(RunFormStatus.FinishedRun);
                    return;
                }
                addMessageLogText(this, new MessageEvent("Lists locked successfully."));
            }

            switch (runType)
            {
                case RunType.Run_Iteration_Zero:
                    Func<int, SequenceData, bool> runZero = do_run;
                    runZero.BeginInvoke(0, runningSequence, null, null);
                    break;
                case RunType.Run_Current_Iteration:
                    Func<SequenceData, bool> runCurrent = do_run;
                    runCurrent.BeginInvoke(runningSequence, null, null);
                    break;
                case RunType.Run_Full_List:
                    Func<bool> runList = do_list_run;
                    runList.BeginInvoke(null, null);
                    break;
                case RunType.Run_Continue_List:
                    Func<bool> runContinueList = do_continue_list_run;
                    runContinueList.BeginInvoke(null, null);
                    break;
                case RunType.Run_Random_Order_List:
                    Func<bool> runRandomList = do_random_order_list_run;
                    runRandomList.BeginInvoke(null, null);
                    break;
            }

        }

        public bool do_continue_list_run()
        {
            addMessageLogText(this, new MessageEvent("Starting continue list run. " + runningSequence.Lists.iterationsCount() + " total iterations. Starting at iteration #" + runningSequence.ListIterationNumber));

            int i = runningSequence.ListIterationNumber;

            bool previousRunSuccessful = calibrationShot(i);
            if (!previousRunSuccessful)
            {
                addMessageLogText(this, new MessageEvent("Aborting list after initial shot."));
                return false;
            }


            for (; i < runningSequence.Lists.iterationsCount(); i++)
            {

                addMessageLogText(this, new MessageEvent("Iteration #" + i));
                previousRunSuccessful = do_run(i, runningSequence);
                if (!previousRunSuccessful)
                {
                    addMessageLogText(this, new MessageEvent("Aborting list run at iteration #" + i));
                    return false;
                }
                if (i != 0)
                {
                    previousRunSuccessful =  calibrationShot(i);
                    if (!previousRunSuccessful)
                    {
                        addMessageLogText(this, new MessageEvent("Aborting list after calibration shot, at iteration #" + i));
                        return false;
                    }
                }
            }
            addMessageLogText(this, new MessageEvent("Continue list run successful."));
            return true;
        }

        private bool calibrationShot(int i)
        {
            if (runningSequence.CalibrationShotsInfo.calibrationShotRequiredOnThisRun(i,
                runningSequence.Lists.iterationsCount()))
            {
                addMessageLogText(this, new MessageEvent("Taking a calibration shot."));
                bool temp = do_run(0, runningSequence.calibrationShotsInfo.CalibrationShotSequence, true);
                if (!temp)
                {
                    addMessageLogText(this, new MessageEvent("Calibration shot failed. Aborting list run."));
                    this.ErrorDetected = true;
                }
                return temp;
            }
            else
                return true;
        }

        private int random_order_run_iteration_number;

        public bool do_random_order_list_run()
        {
            addMessageLogText(this, new MessageEvent("Starting random-order list run, " + runningSequence.Lists.iterationsCount() + " iterations."));
            List<int> iterationsRemaining = new List<int>();
            for (int i = 0; i < runningSequence.Lists.iterationsCount(); i++)
            {
                iterationsRemaining.Add(i);
            }

            random_order_run_iteration_number = 0;

            bool previousRunSuccessful = calibrationShot(random_order_run_iteration_number);
            if (!previousRunSuccessful)
            {
                addMessageLogText(this, new MessageEvent("Aborting list after initial calibration shot."));
                return false;
            }

            while (iterationsRemaining.Count != 0)
            {
                Random rand = new Random();
                int selectedIterationIndex = rand.Next(iterationsRemaining.Count);
                int selectedIteration = iterationsRemaining[selectedIterationIndex];

                addMessageLogText(this, new MessageEvent("Iteration # " + selectedIteration + " (randomly selected)."));
                previousRunSuccessful = do_run(selectedIteration, runningSequence);
                if (!previousRunSuccessful)
                {
                    addMessageLogText(this, new MessageEvent("Aborting randomized list run after " + random_order_run_iteration_number + " randomly selected iterations."));
                    return false;
                }
                random_order_run_iteration_number++;

                previousRunSuccessful = calibrationShot(random_order_run_iteration_number);
                if (!previousRunSuccessful)
                {
                    addMessageLogText(this, new MessageEvent("Aborting list after calibration shot."));
                    return false;
                }

                iterationsRemaining.Remove(selectedIteration);
            }
            addMessageLogText(this, new MessageEvent("Randomized list run successful."));
            return true;
        }

        public bool do_list_run()
        {
            addMessageLogText(this, new MessageEvent("Starting list run, " + runningSequence.Lists.iterationsCount() + " iterations."));

            int i = 0;
            bool previousRunSuccessful = calibrationShot(i);
            

            if (!previousRunSuccessful)
            {
                addMessageLogText(this, new MessageEvent("Aborting list after initial calibration shot."));
                return false;
            }

            for (; i < runningSequence.Lists.iterationsCount(); i++)
            {
                addMessageLogText(this, new MessageEvent("Iteration #" + i));

                previousRunSuccessful = do_run(i, runningSequence);
                if (!previousRunSuccessful)
                {
                    addMessageLogText(this, new MessageEvent("Aborting list run at iteration #" + i));
                    return false;
                }

                if (i != 0)
                {
                    previousRunSuccessful = calibrationShot(i);
                    if (!previousRunSuccessful)
                    {
                        addMessageLogText(this, new MessageEvent("Aborting list after calibration shot, at iteration #" + i));
                        return false;
                    }
                }
            }
            addMessageLogText(this, new MessageEvent("List run successful."));
            return true;
        }

        public bool do_run(SequenceData sequence)
        {
            return do_run(runningSequence.ListIterationNumber, sequence);
        }

        public bool do_run(int iterationNumber, SequenceData sequence)
        {
            return do_run(iterationNumber, sequence, false);
        }

        private UInt32 clockID;

        public bool do_run(int iterationNumber, SequenceData sequence, bool calibrationShot)
        {
            if (runCancellation.IsCancellationRequested)
                return false;
            bool keepGoing = true;
            var repeatSession = new FastRepeatSession();
            bool canRepeat = runRepeat && !calibrationShot && !isBackgroundRunform &&
                (runType == RunType.Run_Iteration_Zero || runType == RunType.Run_Current_Iteration);
            var cycle = Stopwatch.StartNew();
            long previousTrigger = -1, previousClockEnd = -1, previousResult = -1, previousLog = -1;
            double previousDuration = 0;
            
           
            while (keepGoing)
            {
                MainClientForm.instance.CurrentlyOutputtingTimestep = null;



                setStatus(RunFormStatus.StartingRun);

                lic_chk();

                if (RunForm.backgroundIsRunning() && !this.isBackgroundRunform)
                {
                    addMessageLogText(this, new MessageEvent("A background run is still running. Waiting for it to terminate..."));
                    RunForm.abortAtEndOfNextBackgroundRun();
                    setStatus(RunFormStatus.ClosableOnly);
                    while (RunForm.backgroundIsRunning())
                    {
                        Thread.Sleep(50);
                    }

                    if (this.IsDisposed)
                    {
                        addMessageLogText(this, new MessageEvent("Foreground run form was closed before background run terminated. Aborting foreground run."));
                        return false;
                    }


                    setStatus(RunFormStatus.StartingRun);

                }

                addMessageLogText(this, new MessageEvent("Starting Run."));



                updateTitleBar(calibrationShot);

                // Begin section of undocumented Paris code that Aviv doesn't understand.
                bool wrongSavePath = false;
                try
                {
                    if (Storage.settingsData.SavePath != "" && !System.IO.Directory.Exists(Storage.settingsData.SavePath))
                        wrongSavePath = true;

                }
                catch
                {
                    wrongSavePath = true;
                }

                if (wrongSavePath)
                {
                    addMessageLogText(this, new MessageEvent("Unable to locate save path. Aborting run. See the SavePath setting (under Advanced->Settings Explorer)."));

                    setStatus(RunFormStatus.FinishedRun);
                    return false;
                }
                // End section of undocumented Paris code that Aviv doesn't understand

                if (!sequence.Lists.ListLocked)
                {
                    if (calibrationShot)
                    {
                        addMessageLogText(this, new MessageEvent("Calibration shot error -- Lists in the calibration shot are not locked. They must be locked manually. Please open your calibration sequence file, lock the lists, save your calibration sequence, and then re-import the calibration shot in this sequence."));
                        addMessageLogText(this, new MessageEvent("Skipping calibration shot and aborting run as a result of previous error."));
                        ErrorDetected = true;
                        setStatus(RunFormStatus.FinishedRun);
                        return false;
                    }

                    addMessageLogText(this, new MessageEvent("Lists not locked, attempting to lock them..."));

                    WordGenerator.MainClientForm.instance.variablesEditor.tryLockLists();

                    if (!sequence.Lists.ListLocked)
                    {
                        addMessageLogText(this, new MessageEvent("Unable to lock lists. Aborting run. See the Variables tab."));
                        ErrorDetected = true;

                        setStatus(RunFormStatus.FinishedRun);
                        return false;
                    }
                    addMessageLogText(this, new MessageEvent("Lists locked successfully."));
                }



                sequence.ListIterationNumber = iterationNumber;

                string listBoundVariableValues = "";

                foreach (Variable var in sequence.Variables)
                {
                    if (Storage.settingsData.PermanentVariables.ContainsKey(var.VariableName))
                    {
                        var.PermanentVariable = true;
                        var.PermanentValue = Storage.settingsData.PermanentVariables[var.VariableName];
                    }
                    else
                    {
                        var.PermanentVariable = false;
                    }
                }

                foreach (Variable var in sequence.Variables)
                {

                    if (var.ListDriven && !var.PermanentVariable)
                    {
                        if (listBoundVariableValues == "")
                        {
                            listBoundVariableValues = "List bound variable values: ";
                        }
                        listBoundVariableValues += var.VariableName + " = " + var.VariableValue.ToString() + ", ";
                    }
                }

                if (listBoundVariableValues != "")
                {
                    addMessageLogText(this, new MessageEvent(listBoundVariableValues));
                }


                foreach (Variable var in sequence.Variables)
                {
                    if (var.DerivedVariable)
                    {
                        if (var.parseVariableFormula(sequence.Variables) != null)
                        {
                            addMessageLogText(this, new MessageEvent("Warning! Derived variable " + var.ToString() + " has an an error. Will default to 0 for this run."));
                            ErrorDetected = true;
                        }
                    }
                }
                if (!calibrationShot)
                {
                    foreach (Variable var in sequence.Variables)
                    {
                        if (var.VariableName == "SeqMode")
                        {
                            addMessageLogText(this, new MessageEvent("Detected a variable with special name SeqMode. Nearest integer value " + (int)var.VariableValue + "."));
                            int i = (int)var.VariableValue;
                            if (i >= 0 && i < runningSequence.SequenceModes.Count)
                            {
                                SequenceMode mode = runningSequence.SequenceModes[i];
                                if (runningSequence == Storage.sequenceData)
                                {
                                    addMessageLogText(this, new MessageEvent("Settings sequence to sequence mode " + mode.ModeName + "."));
                                    WordGenerator.MainClientForm.instance.sequencePage.setMode(mode);
                                }
                                else
                                {
                                    addMessageLogText(this, new MessageEvent("Currently running sequence is either a calibration shot or background running sequence. Cannot change the sequence mode of a background sequence. Skipping mode change."));
                                }
                            }
                            else
                            {
                                addMessageLogText(this, new MessageEvent("Warning! Invalid sequence mode index. Ignoring the SeqMode variable."));
                                ErrorDetected = true;
                            }
                        }
                    }
                }


                if (variablePreviewForm != null)
                {
                    addMessageLogText(this, new MessageEvent("Updating variables according to variable preview window..."));
                    int nChanged = variablePreviewForm.refresh(sequence);
                    addMessageLogText(this, new MessageEvent("... " + nChanged + " variable values changed."));
                }


                // Create timestep "loop copies" if there are timestep loops in use
                bool useLoops = false;
                foreach (TimestepGroup tsg in sequence.TimestepGroups)
                {
                    if (tsg.LoopTimestepGroup && sequence.TimestepGroupIsLoopable(tsg) && tsg.LoopCountInt > 1)
                    {
                        useLoops = true;
                    }
                }
                if (useLoops)
                {
                    addMessageLogText(this, new MessageEvent("This sequence makes use of looping timestep groups. Creating temporary loop copies..."));
                    sequence.createLoopCopies();
                    addMessageLogText(this, new MessageEvent("...done"));
                }


                List<string> missingServers = Storage.settingsData.unconnectedRequiredServers();

                if (missingServers.Count != 0)
                {

                    string missingServerList = ServerManager.convertListOfServersToOneString(missingServers);

                    addMessageLogText(this, new MessageEvent("Unable to start run. The following required servers are not connected: " + missingServerList + "."));
                    ErrorDetected = true;
                    setStatus(RunFormStatus.FinishedRun);
                    return false;
                }


                List<LogicalChannel> overriddenDigitals = new List<LogicalChannel>();
                List<LogicalChannel> overriddenAnalogs = new List<LogicalChannel>();

                foreach (LogicalChannel lc in Storage.settingsData.logicalChannelManager.Digitals.Values)
                {
                    if (lc.overridden)
                        overriddenDigitals.Add(lc);
                }

                foreach (LogicalChannel lc in Storage.settingsData.logicalChannelManager.Analogs.Values)
                {
                    if (lc.overridden)
                        overriddenAnalogs.Add(lc);
                }

                if (overriddenDigitals.Count != 0)
                {
                    string list = "";
                    foreach (LogicalChannel lc in overriddenDigitals)
                    {
                        string actingName;
                        if (lc.Name != "" & lc.Name != null)
                        {
                            actingName = lc.Name;
                        }
                        else
                        {
                            actingName = "[Unnamed]";
                        }
                        list += actingName + ", ";
                    }
                    list = list.Remove(list.Length - 2);
                    list += ".";
                    addMessageLogText(this, new MessageEvent("Reminder. The following " + overriddenDigitals.Count + " digital channel(s) are being overridden: " + list));
                }

                if (overriddenAnalogs.Count != 0)
                {
                    string list = "";
                    foreach (LogicalChannel lc in overriddenAnalogs)
                    {
                        string actingName;
                        if (lc.Name != "" & lc.Name != null)
                        {
                            actingName = lc.Name;
                        }
                        else
                        {
                            actingName = "[Unnamed]";
                        }

                        list += actingName + ", ";
                    }
                    list = list.Remove(list.Length - 2);
                    list += ".";
                    addMessageLogText(this, new MessageEvent("Reminder. The following " + overriddenAnalogs.Count + " analog channel(s) are being overridden: " + list));
                }


                long beforeSend = cycle.ElapsedMilliseconds;
                runStartTime = DateTime.Now;

                ServerManager.ServerActionStatus actionStatus;

                // send start timestamp
               addMessageLogText(this, new MessageEvent("Sending run start timestamp."));
                actionStatus = Storage.settingsData.serverManager.setNextRunTimestampOnConnectedServers(runStartTime, addMessageLogText);
                if (actionStatus != ServerManager.ServerActionStatus.Success)
                {
                    addMessageLogText(this, new MessageEvent("Unable to set start timestamp. " + actionStatus.ToString()));
                    ErrorDetected = true;
                    setStatus(RunFormStatus.FinishedRun);
                    return false;
                }



                // send settings data.
               addMessageLogText(this, new MessageEvent("Sending settings data."));
                actionStatus = Storage.settingsData.serverManager.setSettingsOnConnectedServers(Storage.settingsData, addMessageLogText);
                if (actionStatus != ServerManager.ServerActionStatus.Success)
                {
                    addMessageLogText(this, new MessageEvent("Unable to send settings data. " + actionStatus.ToString()));
                    ErrorDetected = true;
                    setStatus(RunFormStatus.FinishedRun);
                    return false;
                }

                // send sequence data.
                long settingsSent = cycle.ElapsedMilliseconds;
                addMessageLogText(this, new MessageEvent("Sending sequence data."));
                bool fastShot;
                try
                {
                    fastShot = canRepeat && repeatSession.Select(Storage.settingsData.serverManager, runStartTime, iterationNumber,
                        sequence, text => addMessageLogText(this, new MessageEvent(text)));
                }
                catch (TimeoutException)
                {
                    addMessageLogText(this, new MessageEvent("Fast repeat selection timed out. Aborting before arming."));
                    ErrorDetected = true;
                    setStatus(RunFormStatus.FinishedRun);
                    return false;
                }
                actionStatus = fastShot ? ServerManager.ServerActionStatus.Success :
                    Storage.settingsData.serverManager.setSequenceOnConnectedServers(sequence, addMessageLogText);
                if (actionStatus != ServerManager.ServerActionStatus.Success)
                {
                    addMessageLogText(this, new MessageEvent("Unable to send sequence data. " + actionStatus.ToString()));
                    ErrorDetected = true;
                    setStatus(RunFormStatus.FinishedRun);
                    return false;
                }

                // generate buffers. 
                long sequenceSent = cycle.ElapsedMilliseconds;
                addMessageLogText(this, new MessageEvent("Preparing output on servers."));
                actionStatus = Storage.settingsData.serverManager.generateBuffersOnConnectedServers(iterationNumber, addMessageLogText);
                if (actionStatus != ServerManager.ServerActionStatus.Success)
                {
                    addMessageLogText(this, new MessageEvent("Unable to generate buffers. " + actionStatus.ToString()));
                    ErrorDetected = true;
                    setStatus(RunFormStatus.FinishedRun);
                    return false;
                }


                // arm tasks.


                long prepared = cycle.ElapsedMilliseconds;
                Random rnd = new Random();
                clockID = (uint)rnd.Next();

                if (softwareClockProvider != null || networkClockProvider!=null)
                {
                    addMessageLogText(this, new MessageEvent("A software clock provider already exists, unexpectedly. Aborting."));
                    return false;
                }

                if (!Storage.settingsData.AlwaysUseNetworkClock)
                {
                    softwareClockProvider = new ComputerClockSoftwareClockProvider(10);
                    softwareClockProvider.addSubscriber(this, 41, 0);
                    softwareClockProvider.ArmClockProvider();
                }

                networkClockProvider = new NetworkClockProvider(clockID);
                networkClockProvider.addSubscriber(this, 41, 1);
                networkClockProvider.ArmClockProvider();

                currentSoftwareclockPriority = 0;


                addMessageLogText(this, new MessageEvent("Arming tasks."));
                actionStatus = Storage.settingsData.serverManager.armTasksOnConnectedServers(clockID, addMessageLogText);
                if (actionStatus != ServerManager.ServerActionStatus.Success)
                {
                    addMessageLogText(this, new MessageEvent("Unable to arm tasks. " + actionStatus.ToString()));
                    ErrorDetected = true;
                    setStatus(RunFormStatus.FinishedRun);
                    return false;
                }

                // generate triggers

                addMessageLogText(this, new MessageEvent("Generating triggers."));
                long armed = cycle.ElapsedMilliseconds;
                actionStatus = Storage.settingsData.serverManager.generateTriggersOnConnectedServers(addMessageLogText);
                if (actionStatus != ServerManager.ServerActionStatus.Success)
                {
                    addMessageLogText(this, new MessageEvent("Unable to generate triggers. " + actionStatus.ToString()));
                    ErrorDetected = true;
                    setStatus(RunFormStatus.FinishedRun);
                    return false;
                }

                long triggerReturned = cycle.ElapsedMilliseconds;
                setStatus(RunFormStatus.Running);


                // async call to progress bar initialization

                Action<double> initProgressBarAction = initializeProgressBar;
                Invoke(initProgressBarAction, new object[] { sequence.SequenceDuration });


                double duration = sequence.SequenceDuration;
                addMessageLogText(this, new MessageEvent("Sequence duration " + duration + " s. Running."));


                // start software clock
                if (softwareClockProvider!=null)
                    softwareClockProvider.StartClockProvider();
                networkClockProvider.StartClockProvider();

                Stopwatch clockWait = Stopwatch.StartNew();
                TimeSpan clockTimeout = TimeSpan.FromSeconds(Math.Max(30.0, duration + 30.0));
                bool clockCompleted = false;
                bool confirmMaster = fastShot && softwareClockProvider != null;
                bool lostConfirmation = false;
                while (!runCancellation.IsCancellationRequested)
                {
                    if (currentSoftwareclockPriority == 0)
                    {
                        if (confirmMaster && cycle.ElapsedMilliseconds - triggerReturned >= Math.Ceiling(duration * 1000.0))
                        {
                            int state = repeatSession.Completion();
                            if (state == 1)
                            {
                                addMessageLogText(this, new MessageEvent("Fast repeat: NI clock and output counts confirmed."));
                                clockCompleted = true;
                                break;
                            }
                            if (state < 0) { lostConfirmation = true; break; }
                            if (state == 0) confirmMaster = false;
                        }
                        if (!confirmMaster && softwareClockProvider != null && (softwareClockProvider.getElapsedTime() >= (200 + duration * 1000.0)))
                        {
                            clockCompleted = true;
                            break;
                        }
                    }
                    else
                        if (networkClockProvider != null && (networkClockProvider.getElapsedTime() >= (duration * 1000.0)))
                        {
                            clockCompleted = true;
                            break;
                        }

                    if (clockWait.Elapsed >= clockTimeout)
                        break;

                    Thread.Sleep(confirmMaster && currentSoftwareclockPriority == 0 ? 5 : 20);
                }


                if (softwareClockProvider!=null)
                    softwareClockProvider.AbortClockProvider();
                softwareClockProvider = null;
                networkClockProvider.AbortClockProvider();
                networkClockProvider = null;

                if (runCancellation.IsCancellationRequested)
                {
                    addMessageLogText(this, new MessageEvent("Run cancelled by user."));
                    setStatus(RunFormStatus.FinishedRun);
                    return false;
                }

                if (!clockCompleted)
                {
                    addMessageLogText(this, new MessageEvent(lostConfirmation ? "Lost NI completion confirmation. Stopping." : "Run timed out while waiting for the sequence clock."));
                    ErrorDetected = true;
                    Storage.settingsData.serverManager.stopAllServers(addMessageLogText);
                    setStatus(RunFormStatus.FinishedRun);
                    return false;
                }



                long clockEnd = cycle.ElapsedMilliseconds;
                MainClientForm.instance.CurrentlyOutputtingTimestep = sequence.dwellWord();



                actionStatus = Storage.settingsData.serverManager.getRunSuccessOnConnectedServers(addMessageLogText);
                if (actionStatus != ServerManager.ServerActionStatus.Success)
                {
                    addMessageLogText(this, new MessageEvent("Run failed, possibly due to a buffer underrun. Please check the server event logs."));
                    ErrorDetected = true;
                    setStatus(RunFormStatus.FinishedRun);
                    return false;
                }


                long resultReceived = cycle.ElapsedMilliseconds;
                if (useLoops)
                    sequence.cleanupLoopCopies();


                addMessageLogText(this, new MessageEvent("Finished run. Writing log file..."));
                RunLog runLog = new RunLog(runStartTime, formCreationTime, sequence, Storage.settingsData, WordGenerator.MainClientForm.instance.OpenSequenceFileName, WordGenerator.MainClientForm.instance.OpenSettingsFileName);
                string fileName = runLog.WriteLogFile();
                if (fileName == null && fastShot) fileName = FastRepeatSession.SaveCollision(runLog);

                if (fileName != null)
                {
                    addMessageLogText(this, new MessageEvent("Log written to " + fileName));
                }
                else
                {
                    addMessageLogText(this, new MessageEvent("Log not written. A file with the same name may already exist."));
                    ErrorDetected = true;
                }

                if (fileName != null)
                {
                    foreach (RunLogDatabaseSettings rset in Storage.settingsData.RunlogDatabaseSettings)
                    {
                        if (!rset.Enabled)
                            continue;

                        RunlogDatabaseHandler handler = null;
                        try
                        {
                            handler = new RunlogDatabaseHandler(rset);
                            handler.addRunLog(fileName, runLog);
                            addMessageLogText(this, new MessageEvent("Run log added to MySQL database at " + rset.Url + "."));
                        }
                        catch (RunLogDatabaseException e)
                        {
                            addMessageLogText(this, new MessageEvent("Unable to add run log to MySQL database at " + rset.Url + ": " + e.Message));
                            ErrorDetected = true;
                            if (rset.VerboseErrorReporting)
                            {
                                ExceptionViewerDialog ev = new ExceptionViewerDialog(e);
                                ev.ShowDialog();
                            }
                        }
                        finally
                        {
                            if (handler != null)
                                handler.closeConnection();
                        }
                    }
                }







                if (previousTrigger >= 0)
                {
                    addMessageLogText(this, new MessageEvent(String.Format(
                        "Repeat ms: estimatedGap={0:F0}, clockExtra={1:F0}, result={2}, log/cleanup={3}, setup={4}, timestamp/settings={5}, sequence={6}, prepare={7}, arm={8}, trigger={9}",
                        triggerReturned-previousTrigger-previousDuration, previousClockEnd-previousTrigger-previousDuration,
                        previousResult-previousClockEnd, previousLog-previousResult, beforeSend-previousLog,
                        settingsSent-beforeSend, sequenceSent-settingsSent, prepared-sequenceSent,
                        armed-prepared, triggerReturned-armed)));
                }
                previousTrigger = triggerReturned;
                previousDuration = duration * 1000.0;
                previousClockEnd = clockEnd;
                previousResult = resultReceived;
                previousLog = cycle.ElapsedMilliseconds;
                if (runRepeat)
                {
                    keepGoing = true;
                }
                else
                    keepGoing = false;

                repeatCount++;

                if (abortAfterThis.Checked)
                {
                    userAborted = true;
                    setStatus(RunFormStatus.FinishedRun);
                    return false;
                }

                setStatus(RunFormStatus.FinishedRun);
            }


            return true;
        }

        private void lic_chk()
        {
            if (WordGenerator.MainClientForm.instance.studentEdition)
                addMessageLogText(this, new MessageEvent("Your Cicero Professional Edition (C) License expired on March 31. You are now running a temporary 24 hour STUDENT EDITION license. Please see http://web.mit.edu/~akeshet/www/Cicero/apr1.html for license renewal information."));
        }

        public bool providerTimerFinished(int priority)
        {
            return true;
        }

        private int currentSoftwareclockPriority = 0;
        public bool reachedTime(UInt32 elapsedTime, int priority) {
            if (priority >= currentSoftwareclockPriority)
            {
                currentSoftwareclockPriority = priority;
                Action<int, SequenceData> updateAction = updateProgressBar;
                BeginInvoke(updateAction, new object[] { (int)elapsedTime, runningSequence });
                return true;
            }
            else 
                return false;
        }

        public bool handleExceptionOnClockThread(Exception e)
        {
            return false;
        }

        private void updateProgressBar(int elapsed_milliseconds, SequenceData sequence)
        {
            try
            {
                TimeStep step = sequence.getTimeStepAtTime((double)elapsed_milliseconds / 1000.0);

                if (step != null)
                {
                    if (!step.LoopCopy)
                        MainClientForm.instance.CurrentlyOutputtingTimestep = step;
                    else
                        MainClientForm.instance.CurrentlyOutputtingTimestep = step.loopOriginalCopy;
                }
                string stepName = "";
                if (step != null)
                    stepName = step.StepName;

                stepLabel.Text = stepName;

                if (elapsed_milliseconds >= progressBar.Maximum)
                {
                    progressBar.Value = progressBar.Maximum;
                    timeLabel.Text = (progressBar.Maximum / 1000.0) + " s";
                }
                else if (elapsed_milliseconds <= 0)
                {
                    progressBar.Value = 0;
                    timeLabel.Text = "0 s";
                }
                else
                {
                    
                    /// Workaround hack for a dumb bug in the windows 7 progress bar.
                    /// The bar insists on animating "gradually" between various set values, but this causes
                    /// it to be about 1 second out of sync with the run.
                    /// However, when reducing the set value of the bar, animation is instant.
                    /// So this code moves the bar forward past the correct point
                    /// so tha the default code can move it back again (which is instant).
                    if (WordGenerator.GlobalInfo.usingWindows7)
                    {
                        progressBar.Value = Math.Min(progressBar.Maximum, elapsed_milliseconds + 1);
                    }

                    progressBar.Value = elapsed_milliseconds;

                    timeLabel.Text = (elapsed_milliseconds / 1000.0) + " s";
                }
            }
            catch (Exception e)
            {
                addMessageLogText(this, new MessageEvent("Except caught while updating progress bar: " + e.Message + e.StackTrace));
            }
        }

        private void initializeProgressBar(double duration)
        {
            progressBar.Value = 0;
            progressBar.Maximum = (int)(duration * 1000.0);
            durationLabel.Text = duration + " s";
            timeLabel.Text = "0 s";
        }


        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);

            if (softwareClockProvider != null)
                softwareClockProvider.AbortClockProvider();
            softwareClockProvider = null;

            if (networkClockProvider != null)
                networkClockProvider.AbortClockProvider();
            networkClockProvider = null;

            WordGenerator.MainClientForm.instance.suppressHotkeys = false;
            if (this.isBackgroundRunform)
            {
                RunForm.backgroundRunningRunform = null;
                if (this.backgroundRunUpdated != null)
                {
                    this.backgroundRunUpdated(this, null);
                }
            }

        }

        private void closeButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void stopButton_Click(object sender, EventArgs e)
        {
            userAborted = true;
            runCancellation.Cancel();

            //Give time for the dwell word to be sent
            isIdle = true;
            this.runAgainButton.Enabled = false;
            System.Timers.Timer idleTimer = new System.Timers.Timer(1000);
            idleTimer.SynchronizingObject = this;
            idleTimer.Elapsed += new System.Timers.ElapsedEventHandler(idleTimer_Elapsed);
            idleTimer.Start();

            if (softwareClockProvider != null)
                softwareClockProvider.AbortClockProvider();
            softwareClockProvider = null;


            if (networkClockProvider != null)
                networkClockProvider.AbortClockProvider();
            networkClockProvider = null;


            addMessageLogText(this, new MessageEvent("Run aborting."));
            Storage.settingsData.serverManager.stopAllServers(addMessageLogText);
            addMessageLogText(this, new MessageEvent("Run aborted."));



            TimeStep step;
            if (isBackgroundRunform)
                step = Storage.sequenceData.dwellWord();
            else
                step = runningSequence.dwellWord();
            if (step != null)
            {
                addMessageLogText(this, new MessageEvent("Attempting to output the dwell timestep."));
                bool success = false;

                success = ClientRunner.instance.outputTimestepNow(step, false, false);


                if (success)
                {
                    addMessageLogText(this, new MessageEvent("Dwell output successfull."));
                }
                else
                {
                    addMessageLogText(this, new MessageEvent("Dwell output unsuccessfull."));
                    ErrorDetected = true;
                }
            }
            this.setStatus(RunFormStatus.FinishedRun);
        }

        private void runAgainButton_Click(object sender, EventArgs e)
        {
            startRun();
        }




        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool RegisterHotKey(
            IntPtr hWnd, // handle to window    
            int id, // hot key identifier    
            KeyModifiers fsModifiers, // key-modifier options    
            Keys vk    // virtual-key code    
            );

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool UnregisterHotKey(
            IntPtr hWnd,
            int id
            );


        public enum KeyModifiers        //enum to call 3rd parameter of RegisterHotKey easily
        {
            None = 0,
            Alt = 1,
            Control = 2,
            Shift = 4,
            Windows = 8
        }


        const int WM_HOTKEY = 0x0312;

        protected override void WndProc(ref Message m)
        {

            switch (m.Msg)
            {
                // handle hotkey, based on the type of object bound to it
                case WM_HOTKEY:
                    {


                        int id = (int)m.WParam;
                        if (hotkeyButtons.ContainsKey(id))
                        {
                            Button bt = hotkeyButtons[id];
                            if (bt != null)
                                bt.PerformClick();
                        }


                    }
                    break;
            }


            base.WndProc(ref m);

        }

        private void RunForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!closeButton.Enabled)
            {
                e.Cancel = true;
                return;
            }

            runCancellation.Cancel();

            runningSequence.cleanupLoopCopies();

            if (variablePreviewForm != null)
                variablePreviewForm.Close();
        }


        private void RunForm_Activated(object sender, EventArgs e)
        {
            registerAllHotkeys();
        }

        private void RunForm_Deactivate(object sender, EventArgs e)
        {
            unregisterAllHotkeys();
        }

        //ReEnables the Run Again Button
        private void idleTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            this.runAgainButton.Enabled = true;
            isIdle = false;
            (sender as System.Timers.Timer).Stop();
        }

        private void textBox1_Click(object sender, EventArgs e)
        {
            this.ErrorDetected = false;
        }

        private WordGenerator.Controls.VariablePreviewEditorForm variablePreviewForm;

        private void showVariablePreviewCheckbox_CheckedChanged(object sender, EventArgs e)
        {
            if (!this.isBackgroundRunform)
            {
                if (showVariablePreviewCheckbox.Checked)
                {
                    variablePreviewForm = new Controls.VariablePreviewEditorForm(runningSequence.Variables);
                    variablePreviewForm.FormClosed += new FormClosedEventHandler(variablePreviewForm_FormClosed);
                    variablePreviewForm.Show();
                }
                else
                {
                    if (variablePreviewForm != null)
                        variablePreviewForm.Close();
                    variablePreviewForm = null;
                }
            }
        }

        void variablePreviewForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            variablePreviewForm = null;
            showVariablePreviewCheckbox.Checked = false;
        }


        #region Background running
        private static RunForm backgroundRunningRunform = null;
        private bool isBackgroundRunform = false;
        private event EventHandler backgroundRunUpdated;
        private bool userAborted = false;
        public static void beginBackgroundRunAsLoop(SequenceData sequenceToRun, RunType runtype, bool runRepeat, EventHandler updateCallback) {
            backgroundRunningRunform = new RunForm(sequenceToRun, runtype, runRepeat);
            backgroundRunningRunform.isBackgroundRunform = true;
            backgroundRunningRunform.showVariablePreviewCheckbox.Visible = false;
            backgroundRunningRunform.backgroundRunUpdated += updateCallback;
            backgroundRunningRunform.Show();
        }

        public static bool backgroundIsRunning()
        {
            return RunForm.backgroundRunningRunform != null;
        }

        public static void bringBackgroundRunFormToFront()
        {
            if (RunForm.backgroundRunningRunform != null)
            {
                RunForm.backgroundRunningRunform.BringToFront();
                RunForm.backgroundRunningRunform.Focus();
            }
        }

        public static void abortAtEndOfNextBackgroundRun()
        {
            if (backgroundRunningRunform != null)
            {
                Action enableAbortCheck = () => backgroundRunningRunform.abortAfterThis.Checked = true;
                backgroundRunningRunform.BeginInvoke(enableAbortCheck);
            }
        }
        #endregion

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}



