using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using DataStructures;

namespace WordGenerator.Controls
{
    public partial class SequencePage : UserControl
    {

        private bool created = false;

        private bool hideHiddenTimesteps = false;

        private bool horizontalScrollingEventsCalled = false;
        private bool verticalScrollingEventsCalled = false;

        public event EventHandler<MessageEvent> messageLog;

        public TimestepEditor getTimestepEditor(TimeStep timeStep)
        {
            foreach (Control con in timeStepsFlowPanel.Controls)
            {
                TimestepEditor editor = con as TimestepEditor;
                if (editor != null)
                {
                    if (editor.StepData == timeStep)
                    {
                        return editor;
                    }
                }
            }
            return null;
        }

        public void markAllTimesteps()
        {
            foreach (Control con in timeStepsFlowPanel.Controls)
            {
                TimestepEditor ed = con as TimestepEditor;
                if (ed != null)
                    ed.Marked = true;
            }
        }

        public void unmarkAllTimesteps()
        {
            foreach (Control con in timeStepsFlowPanel.Controls)
            {
                TimestepEditor ed = con as TimestepEditor;
                if (ed != null)
                    ed.Marked = false;
            }
        }

        /// <summary>
        /// True if the timesteps with their "hide" bool set to on should be hidden. False if they should be shown.
        /// </summary>
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool HideHiddenTimesteps
        {
            get { return hideHiddenTimesteps; }
            set { 
                hideHiddenTimesteps = value;
                if (created)
                    layoutTimestepEditors();
            }
        }

        public SequencePage()
        {
            timestepEditors = new List<TimestepEditor>();

            InitializeComponent();
            timeStepsPanel.HorizontalScroll.SmallChange = TimestepEditor.TimestepEditorWidth;
            digitalGrid.ColWidth = TimestepEditor.TimestepEditorWidth;
            digitalGrid.RowHeight = 18;
            created = true;

            timeStepsPanel.MouseWheel += new MouseEventHandler(timeStepsPanel_MouseWheel);

            this.digitalChannelLabelsPanel.rowHeight = 18;

            analogPreviewPane.colWidth = TimestepEditor.TimestepEditorWidth;
            analogPreviewPane.rowHeight = 50;
            analogPreviewPane.enable();


            digitalGrid.ContainerSize = digitalGridPanel.Size;

          

            this.analogChannelLabelsPanel.rowHeight = 50;


            toolTip1.SetToolTip(analogPreviewUpdate, "Re-draw the analog previous pane.");

            repairDigitalMargin();
            repairAnalogMargin();

            
        }

        public void insertTimestepEditor(TimestepEditor ed, int index)
        {
            registerTimestepEditorEvents(ed);
            timeStepsFlowPanel.Controls.Add(ed);
            updateTimestepEditorsAfterSequenceModeOrTimestepGroupChange();
        }

        public void moveTimestepEditor(int currentIndex, int destinationIndex)
        {

            updateTimestepEditorsAfterSequenceModeOrTimestepGroupChange();

        }

        public void removeTimestepEditor(TimestepEditor editor)
        {
            timeStepsFlowPanel.Controls.Remove(editor);
            editor.Dispose();
            updateTimestepEditorsAfterSequenceModeOrTimestepGroupChange();
        }

        public void updateTimestepEditorNumbers()
        {
            layoutTimestepColumns();
        }

        private bool layoutTimestepColumns()
        {
            bool changed = timestepEditors.Count != timeStepsFlowPanel.Controls.Count;
            // The sequence owns the order. WinForms child indices can change independently.
            var editors = new Dictionary<TimeStep, TimestepEditor>();
            foreach (TimestepEditor editor in timeStepsFlowPanel.Controls)
                editors.Add(editor.StepData, editor);

            timeStepsFlowPanel.SuspendLayout();
            try
            {
                timestepEditors.Clear();
                int x = 0;
                List<TimeStep> steps = Storage.sequenceData.TimeSteps;
                for (int i = 0; i < steps.Count; i++)
                {
                    TimeStep step = steps[i];
                    TimestepEditor editor;
                    if (step == null || !editors.TryGetValue(step, out editor))
                        continue;

                    int index = timestepEditors.Count;
                    if (timeStepsFlowPanel.Controls[index] != editor)
                    {
                        timeStepsFlowPanel.Controls.SetChildIndex(editor, index);
                        changed = true;
                    }
                    timestepEditors.Add(editor);
                    if (editor.StepNumber != i + 1)
                    {
                        changed = true;
                        editor.StepNumber = i + 1;
                    }
                    editor.TabIndex = i;

                    // Visible also reflects the parent tab, so use the model for column spacing.
                    bool show = !hideHiddenTimesteps || !step.StepHidden;
                    changed |= editor.Visible != show || (show && (editor.Left != x || editor.Top != 0));
                    editor.Visible = show;
                    if (show)
                    {
                        editor.SetBounds(x, 0, TimestepEditor.TimestepEditorWidth, TimestepEditor.TimestepEditorHeight);
                        x += TimestepEditor.TimestepEditorWidth;
                    }
                }
                timeStepsFlowPanel.Size = new Size(Math.Max(1, x), TimestepEditor.TimestepEditorHeight);
                beginHintLabel.Visible = steps.Count == 0;
                return changed;
            }
            finally
            {
                timeStepsFlowPanel.ResumeLayout();
            }
        }

        private int timeStepsHorizScrollBackupValue;

        void timeStepsPanel_MouseWheel(object sender, MouseEventArgs e)
        {
            if (timeStepsHorizScrollBackupValue != timeStepsPanel.HorizontalScroll.Value)
            {
                this.timeStepsPanel_Scroll(this, new ScrollEventArgs(ScrollEventType.ThumbPosition, timeStepsPanel.HorizontalScroll.Value));
            }
        }

        public void updateOverrideCount()
        {
            int analogsOv=0;
            foreach (LogicalChannel lc in Storage.settingsData.logicalChannelManager.Analogs.Values)
                if (lc.overridden)
                    analogsOv++;

            int digitalsOv = 0;
            foreach (LogicalChannel lc in Storage.settingsData.logicalChannelManager.Digitals.Values)
                if (lc.overridden)
                    digitalsOv++;

            if (analogsOv == 0)
            {
                analogOverridesCountLabel.Text = "";
            }
            else {
                analogOverridesCountLabel.Text = analogsOv.ToString() + " analog(s) overridden.";
            }

            if (digitalsOv==0) {
                digitalOverridesCountLabel.Text = "";
            }
            else {
                digitalOverridesCountLabel.Text = digitalsOv.ToString() + " digital(s) overridden.";
            }

        }

        public void updateAllPulseIndicators()
        {
            foreach (Control con in timeStepsFlowPanel.Controls)
            {
                TimestepEditor ed = con as TimestepEditor;
                if (ed != null)
                    ed.updatePulsesIndicator();
            }
        }

        public void layoutAll()
        {

            layoutTimestepEditors();
            layoutSettingsData();
            layoutTheRest();
        }

        public void layoutSettingsData()
        {
            this.digitalChannelLabelsPanel.layout();
            this.analogChannelLabelsPanel.layout();
        }

        private bool modeBoxBeingChanged = false;

        public void layoutTheRest()
        {
            this.seqDescBox.Text = Storage.sequenceData.SequenceDescription;
            this.seqNameBox.Text = Storage.sequenceData.SequenceName;

            this.hideHiddenTimestepsCheckbox.Checked = Storage.sequenceData.stepHidingEnabled;

            if (Storage.sequenceData.TimeSteps.Count == 0)
            {
                this.analogPreviewUpdate.Visible = false;
                this.hideHiddenTimestepsCheckbox.Visible = false;
                this.analogPreviewAutoUpdate.Visible = false;
            }
            else
            {
                this.hideHiddenTimestepsCheckbox.Visible = true;
                this.analogPreviewAutoUpdate.Visible = true;
                this.analogPreviewUpdate.Visible = true;
            }

            if (WordGenerator.MainClientForm.instance != null)
                WordGenerator.MainClientForm.instance.cursorWait();
            try
            {
                digitalGrid.updateSize();
            }
            finally
            {
                if (WordGenerator.MainClientForm.instance != null)
                    WordGenerator.MainClientForm.instance.cursorWaitRelease();
            }

            repairAllMargins(this, null);

            this.runControl1.layout();

            this.analogPreviewPane.redrawBuffer();
            this.analogPreviewPane.Refresh();
            handleHorizScroll(-timeStepsPanel.AutoScrollPosition.X);

            modeBoxBeingChanged = true;

            modeBox.Items.Clear();
            modeTextBox.Text = "";
            if (Storage.sequenceData.SequenceModes.Count != 0)
            {
                modeBox.Enabled = true;
                modeTextBox.Enabled = true;
                foreach (SequenceMode mode in Storage.sequenceData.SequenceModes)
                {
                    modeBox.Items.Add(mode);
                }
                
                modeBox.SelectedItem = Storage.sequenceData.CurrentMode;
                if (Storage.sequenceData.CurrentMode != null)
                {
                    modeTextBox.Text = Storage.sequenceData.CurrentMode.ModeName;
                }
            }
            else
            {
                modeBox.Enabled = false;
                modeTextBox.Enabled = false;
            }

            modeBoxBeingChanged = false;

            //WordGenerator.mainClientForm.instance.analogGroupEditor1.updateRunOrderPanel();


        }


        public void updateTimestepEditorsAfterSequenceModeOrTimestepGroupChange()
        {
            bool changed = layoutTimestepColumns();
            foreach (TimestepEditor editor in timestepEditors)
                editor.refreshButtonsAndGroupIndicator();
            if (changed)
                layoutTheRest();
        }

        private List<TimestepEditor> timestepEditors;

        public List<TimestepEditor> TimestepEditors
        {
            get { return timestepEditors; }
        }


        /// <summary>
        /// This function is somewhat time consuming, especially with long sequence files.
        /// A 100-timestep long sequence will take ~8 seconds to run this function.
        /// Avoid calling it unnecessarily.
        /// </summary>
        private void layoutTimestepEditors() 
        {
            this.SuspendLayout();

            timeStepsFlowPanel.Visible = false;

            timeStepsFlowPanel.SuspendLayout();
            // remove old timestep editors


            timeStepsFlowPanel.Controls.Clear();

            foreach (TimestepEditor ed in timestepEditors)
            {
                ed.Dispose();
            }
            timestepEditors.Clear();

            



            List<TimeStep> timeSteps = Storage.sequenceData.TimeSteps;
            for (int i = 0; i < timeSteps.Count; i++)
            {

                if (timeSteps[i] != null)
                {

                    // show the timestep
                    TimestepEditor editor = new TimestepEditor(timeSteps[i], i + 1);
                    //      editor.Location = new Point(timestepEditorPlaceholder.Location.X + count * timestepEditorPlaceholder.Width,
                    //          timestepEditorPlaceholder.Location.Y);
                    registerTimestepEditorEvents(editor);
                    //this.timeStepsPanel.BufferedControls.Add(editor);

                    timestepEditors.Add(editor);

                }

            }

            this.timeStepsFlowPanel.Controls.AddRange(timestepEditors.ToArray());
            updateTimestepEditorNumbers();

            this.ResumeLayout();

            this.Invalidate();
            timeStepsFlowPanel.ResumeLayout();
            timeStepsFlowPanel.Visible = true; 

        }

        public void registerTimestepEditorEvents(TimestepEditor editor)
        {
            editor.updateGUI += new EventHandler(timeStepEditor_updateGUI);
            editor.messageLog += messageLog;
        }

        void timeStepEditor_updateGUI(object sender, EventArgs e)
        {
            refreshAnalogPreviewIfAutomatic();
        }

        public void refreshAnalogPreviewIfAutomatic()
        {
            if (analogPreviewAutoUpdate.Checked)
            {
                analogPreviewPane.redrawBuffer();
                analogPreviewPane.Invalidate();


                //WordGenerator.mainClientForm.instance.analogGroupEditor1.updateRunOrderPanel();
            }
        }

        public void scrollToTimestep(TimeStep step)
        {
            foreach (Control con in timeStepsFlowPanel.Controls)
            {
                TimestepEditor ed = con as TimestepEditor;
                if (ed != null)
                {
                    if (ed.StepData == step)
                    {
                        timeStepsPanel.ScrollControlIntoView(ed);
                        forceUpdateAllScrollbars();
                        return;
                    }
                }
            }
        }


        /// <summary>
        /// This function is necessary because Microsoft, in all its wisdom, decided that certain scroll-causing
        /// actions do not raise a scroll event, and thus allows the multiple horiz scrollbars to get out of sync. Calling this 
        /// function scrolls all of the horizontal bars to the value of the timesteps panel bar. It also forces the analog and digital
        /// vertical bars back into sync.
        /// </summary>
        public void forceUpdateAllScrollbars()
        {
           
            if (timeStepsPanel != null)
            {
        
                handleHorizScroll(-timeStepsPanel.AutoScrollPosition.X);
            }

            if (digitalChannelLabelsPanel != null)
            {
                ScrollProperties prop = digitalChannelLabelsPanel.VerticalScroll;
                double frac = ((double)(prop.Value - prop.Minimum)) / ((double)(prop.Maximum - prop.Minimum - prop.LargeChange));
                handleDigitalVerticalScroll(frac);
            }

            if (analogChannelLabelsPanel != null)
            {
                ScrollProperties prop = analogChannelLabelsPanel.VerticalScroll;
                double frac = ((double)(prop.Value - prop.Minimum)) / ((double)(prop.Maximum - prop.Minimum - prop.LargeChange));
                handleAnalogVerticalScroll(frac);

            }


        }


        private void timeStepsPanel_Scroll(object sender, ScrollEventArgs e)
        {
            if (e.ScrollOrientation == ScrollOrientation.HorizontalScroll)
            {
                handleHorizScroll(e.NewValue);
            }
            this.timeStepsHorizScrollBackupValue = timeStepsPanel.HorizontalScroll.Value;
        }

        public double getScrollFraction(ScrollEventArgs e, ScrollProperties prop)
        {
            if (e.Type == ScrollEventType.First)
                return 0;
            if (e.Type == ScrollEventType.Last)
                return 1;
            int scrollRange = prop.Maximum - prop.Minimum - prop.LargeChange;
            if (scrollRange <= 0)
                return 0;

            double fraction = ((double)(e.NewValue - prop.Minimum)) / scrollRange;
            return Math.Max(0, Math.Min(1, fraction));
        }



        public void scrollToFrac(double frac, ScrollProperties prop)
        {
            frac = Math.Max(0, Math.Min(1, frac));
            int maximumValue = Math.Max(prop.Minimum, prop.Maximum - prop.LargeChange);
            int temp = (int)(prop.Minimum + frac * (maximumValue - prop.Minimum));
            temp = Math.Max(prop.Minimum, Math.Min(maximumValue, temp));
            // I have no idea why this shit is necessary, but the scrollbar value property is Lazy!. Sometimes its value 
            // doesn't change even when you set it. Kludge solution, attempt to set it 10 times. If it still doesn't work, give up
            // (we don't want to enter an infinite loop)
            for (int i = 0; i < 10; i++)
            {

                prop.Value = temp;
                if (prop.Value == temp)
                    break;
            }

            if (prop.Value != temp)
            {
                messageLog(this, new MessageEvent("Scrollbar issues!!!"));
            }

   //         System.Threading.Thread.Sleep(100);
   //         if (prop.Value != temp)
   //             throw new Exception("Microsoft sucks.");
        }


        private void digitalGrid1_Scroll(object sender, ScrollEventArgs e)
        {
            if (e.ScrollOrientation == ScrollOrientation.HorizontalScroll)
            {
                handleHorizScroll(e.NewValue);
            }
            else
            {
                double frac = getScrollFraction(e, digitalGrid.VerticalScroll);
                handleDigitalVerticalScroll(frac);
            }
        }

        private static void scrollColumnTo(ScrollableControl pane, int offset)
        {
            int x = Math.Max(0, Math.Min(offset, pane.DisplayRectangle.Width - pane.ClientSize.Width));
            if (-pane.AutoScrollPosition.X != x)
                pane.AutoScrollPosition = new Point(x, -pane.AutoScrollPosition.Y);
        }

        private void handleHorizScroll(int offset)
        {
            
            if (!horizontalScrollingEventsCalled)
            {
                horizontalScrollingEventsCalled = true;
                try
                {
                    scrollColumnTo(digitalGridPanel, offset);
                    scrollColumnTo(timeStepsPanel, offset);
                    scrollColumnTo(analogPreviewPane, offset);
                }
                catch (Exception ex)
                {
                    messageLog(this, new MessageEvent("Scrollings issues: " + ex.Message));
                }
                finally
                {
                    horizontalScrollingEventsCalled = false;
                }
            }

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            this.hideHiddenTimesteps = hideHiddenTimestepsCheckbox.Checked;
            Storage.sequenceData.stepHidingEnabled = hideHiddenTimestepsCheckbox.Checked;

            showOrHideHiddenTimestepEditors();

            this.layoutTheRest();
        }

        /// <summary>
        /// Leo C. Stein personally witnessed the creation of this function, and saw it was good.
        /// April 27, 2008.
        /// </summary>
        public void showOrHideHiddenTimestepEditors()
        {
            WordGenerator.MainClientForm.instance.cursorWait();
            try
            {
                updateTimestepEditorNumbers();
            }
            finally
            {
                WordGenerator.MainClientForm.instance.cursorWaitRelease();
            }
        }

        private void addNewTimestepToolStripMenuItem_Click(object sender, EventArgs e)
        {

            if (Storage.sequenceData != null)
            {
                Storage.sequenceData.TimeSteps.Add(new TimeStep("New Timestep"));
                WordGenerator.MainClientForm.instance.RefreshSequenceDataToUI();
            }
        }

        private void analogPreviewPane1_Scroll(object sender, ScrollEventArgs e)
        {
            if (e.ScrollOrientation == ScrollOrientation.HorizontalScroll)
            {
                handleHorizScroll(e.NewValue);
            }
            else
            {
                double frac = getScrollFraction(e, analogPreviewPane.VerticalScroll);
                handleAnalogVerticalScroll(frac);
            }
        }

        private const int scrollbarSize = 16;

        private bool aligningColumns;

        private void repairRightMargin()
        {
            if (aligningColumns || !created)
                return;

            aligningColumns = true;
            try
            {
                // Include the previous margin so a disappearing scrollbar releases its space.
                int top = timeStepsPanel.ClientSize.Width + timeStepsPanel.Margin.Right;
                int digital = digitalGridPanel.ClientSize.Width + digitalGridPanel.Margin.Right;
                int analog = analogPreviewPane.ClientSize.Width + analogPreviewPane.Margin.Right;
                int width = Math.Min(top, Math.Min(digital, analog));
                if (width <= 0)
                    return;

                timeStepsPanel.Margin = new Padding(0, 0, top - width, 0);
                digitalGridPanel.Margin = new Padding(0, 0, digital - width, 0);
                analogPreviewPane.Margin = new Padding(0, 0, analog - width, 0);
                handleHorizScroll(-timeStepsPanel.AutoScrollPosition.X);
            }
            finally
            {
                aligningColumns = false;
            }
        }

        private void repairDigitalMargin()
        {
            if (digitalGridPanel.HorizontalScroll.Visible)
            {
                if (digitalChannelLabelsPanel.Margin.Bottom != scrollbarSize)
                {
                    digitalChannelLabelsPanel.Margin = new Padding(0, 0, 0, scrollbarSize);
                    digitalChannelLabelsPanel.Refresh();
                }
            }
            else
            {
                if (digitalChannelLabelsPanel.Margin.Bottom != 0)
                {
                    digitalChannelLabelsPanel.Margin = new Padding(0, 0, 0, 0);
                    digitalChannelLabelsPanel.Refresh();
                }
            }
        }

        private void repairAnalogMargin()
        {
            if (analogPreviewPane.HorizontalScroll.Visible)
            {
                if (analogChannelLabelsPanel.Margin.Bottom != scrollbarSize)
                {
                    analogChannelLabelsPanel.Margin = new Padding(0, 0, 0, scrollbarSize);
                    analogChannelLabelsPanel.Refresh();
                }
            }
            else
            {
                if (analogChannelLabelsPanel.Margin.Bottom != 0)
                {
                    analogChannelLabelsPanel.Margin = new Padding(0, 0, 0, 0);
                    analogChannelLabelsPanel.Refresh();
                }
            }
        }

        private void digitalGridPanel_Scroll(object sender, ScrollEventArgs e)
        {
            if (e.ScrollOrientation == ScrollOrientation.HorizontalScroll)
            {
                handleHorizScroll(e.NewValue);
            }
            else
            {
                double frac = getScrollFraction(e, digitalGridPanel.VerticalScroll);
                handleDigitalVerticalScroll(frac);
            }
        }

        private void analogPreviewUpdate_Click(object sender, EventArgs e)
        {
            this.analogPreviewPane.redrawBuffer();
            this.analogPreviewPane.Invalidate();
            //WordGenerator.mainClientForm.instance.analogGroupEditor1.updateRunOrderPanel();
        }


        private void analogChannelLabelsPanel1_Scroll(object sender, ScrollEventArgs e)
        {
            if (e.ScrollOrientation == ScrollOrientation.VerticalScroll)
            {
                double frac = getScrollFraction(e, analogChannelLabelsPanel.VerticalScroll);
                handleAnalogVerticalScroll(frac);
            }
        }

        private void handleAnalogVerticalScroll(double frac)
        {

            if (!verticalScrollingEventsCalled)
            {
                verticalScrollingEventsCalled = true;
                try
                {
                    scrollToFrac(frac, analogChannelLabelsPanel.VerticalScroll);
                    scrollToFrac(frac, analogPreviewPane.VerticalScroll);
                }
                catch (Exception)
                {
                }
                verticalScrollingEventsCalled = false;
            }

        }

        private void digitalChannelLabelsPanel1_Scroll(object sender, ScrollEventArgs e)
        {
            if (e.ScrollOrientation == ScrollOrientation.VerticalScroll)
            {
                double frac = getScrollFraction(e, digitalChannelLabelsPanel.VerticalScroll);
                handleDigitalVerticalScroll(frac);
            }
        }

        private void handleDigitalVerticalScroll(double frac)
        {

            if (!verticalScrollingEventsCalled)
            {

                verticalScrollingEventsCalled = true;
                try
                {
                    scrollToFrac(frac, digitalGridPanel.VerticalScroll);
                    scrollToFrac(frac, digitalChannelLabelsPanel.VerticalScroll);
                }
                catch (Exception)
                {
                }
                verticalScrollingEventsCalled = false;
            }

        }

        private void SequencePage_Click(object sender, EventArgs e)
        {
            this.Focus();
        }

        private void seqNameBox_TextChanged(object sender, EventArgs e)
        {
            if (Storage.sequenceData != null)
            {
                Storage.sequenceData.SequenceName = seqNameBox.Text;
                if (WordGenerator.MainClientForm.instance!=null)
                    WordGenerator.MainClientForm.instance.updateFormTitle();
            }
        }

        private void seqDescBox_TextChanged(object sender, EventArgs e)
        {
            if (Storage.sequenceData != null)
            {
                Storage.sequenceData.SequenceDescription = seqDescBox.Text;
            }
        }


        private void analogPreviewPane1_Click(object sender, EventArgs e)
        {
            // mousewheel event handled by timestepspanel.
            timeStepsPanel.Focus();
        }

        private void analogChannelLabelsPanel1_Enter(object sender, EventArgs e)
        {
            // these apparently caused the program to freeze
    //        timeStepsPanel.Focus();
        }

        private void digitalChannelLabelsPanel1_Enter(object sender, EventArgs e)
        {
            // apparently caused program to freeze
    //        timeStepsPanel.Focus();
        }

        private void digitalGridPanel_SizeChanged(object sender, EventArgs e)
        {
            repairDigitalMargin();
        }

        private void repairAllMargins(object sender, EventArgs e)
        {
            repairDigitalMargin();
            repairAnalogMargin();
            repairRightMargin();
        }

        private void SequencePage_SizeChanged(object sender, EventArgs e)
        {
            repairAllMargins(this, null);
        }

        private void splitContainer1_SplitterMoved(object sender, SplitterEventArgs e)
        {
            repairAllMargins(sender, e);
        }

        private void SequencePage_Enter(object sender, EventArgs e)
        {
            repairAllMargins(sender, e);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            repairAllMargins(sender, e);
        }

        private void createMode_Click(object sender, EventArgs e)
        {
            SequenceMode newMode = SequenceMode.createSequenceMode(Storage.sequenceData);
            Storage.sequenceData.SequenceModes.Add(newMode);
            Storage.sequenceData.CurrentMode = newMode;
            newMode.ModeName = "New Mode";
            layoutTheRest();
        }

        private void storeMode_Click(object sender, EventArgs e)
        {
            if (Storage.sequenceData.CurrentMode != null)
            {
                SequenceMode newMode = SequenceMode.createSequenceMode(Storage.sequenceData);
                Storage.sequenceData.CurrentMode.ModeName = modeTextBox.Text;
                Storage.sequenceData.CurrentMode.TimestepEntries = newMode.TimestepEntries;
                layoutTheRest();
            }
        }

        private void destroyMode_Click(object sender, EventArgs e)
        {
            if (Storage.sequenceData.CurrentMode != null)
            {
                if (Storage.sequenceData.SequenceModes.Contains(Storage.sequenceData.CurrentMode))
                {
                    DialogResult res = MessageBox.Show("Delete mode?", "Are you sure you want to delete this mode?", MessageBoxButtons.YesNo);
                    if (res == DialogResult.Yes)
                    {
                        Storage.sequenceData.SequenceModes.Remove(Storage.sequenceData.CurrentMode);
                        Storage.sequenceData.CurrentMode = null;
                        layoutTheRest();
                    }
                }
            }
        }

        /// <summary>
        /// Used for thread safe changing of selected mode. Called from RunForm.
        /// </summary>
        /// <param name="mode"></param>
        public void setMode(SequenceMode mode)
        {
            Action setItem = () => modeBox.SelectedItem = mode;
            Invoke(setItem);
        }

        private void modeBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new EventHandler(modeBox_SelectedIndexChanged), new object[] { sender, e });
            }
            else
            {
                if (!modeBoxBeingChanged)
                {
                    Storage.sequenceData.CurrentMode = modeBox.SelectedItem as SequenceMode;
                    if (Storage.sequenceData.CurrentMode != null)
                    {
                        string message = SequenceMode.applySequenceMode(Storage.sequenceData, Storage.sequenceData.CurrentMode);

                        updateTimestepEditorsAfterSequenceModeOrTimestepGroupChange();
                        layoutTheRest();

                        if (message != null)
                        {
                            MessageBox.Show("Note when applying sequence mode. " + message + " To add these missing entries, click the Store button.");
                        }
                    }
                }
            }
        }

        private void beginHintLabel_Click(object sender, EventArgs e)
        {

        }

        private void timeStepsPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void runControl1_Load(object sender, EventArgs e)
        {

        }
    }
}
