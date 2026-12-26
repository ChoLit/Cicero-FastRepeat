using System;
using DataStructures;
using System.Windows.Forms;
using System.Runtime.Serialization;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace WordGenerator
{
    /// <summary>
    /// The Storage class is a static container for application-related data. Its main components (henceforth referred to as
    /// the "Storage subclasses") are:
    ///     1) clientStartupSettings;
    ///     2) settingsData;
    ///     3) sequenceData;
    /// For further details on each subclass, please see the associated source file.
    /// </summary>
    public class Storage
    {
        private static string clientStartupSettingsFileName;

        public static ClientStartupSettings clientStartupSettings;
        public static SettingsData settingsData;

        public static SequenceData sequenceData;

        public static Waveform clipboardWaveform;

        private static Storage dummy = new Storage();

        private static event EventHandler<MessageEvent> messageLog;

        public static void registerMessageLogHandler(EventHandler<MessageEvent> handler) {
            messageLog+=handler;
        }

        private static void safeMessageLog(MessageEvent message) {
            if (messageLog != null)
                messageLog(dummy, message);
        }




        /// <summary>
        /// The SaveAndLoad class is a collection of methods that implement (as the title suggests!) saving and loading of
        /// the Storage subclasses. The private Load(...), Save(...), PromptOpenFileDialog(...) are basic methods that implement the
        /// .NET mechanism for serialization. From the application, we indicate that we want to save or load by invoking the
        /// appropriate public intermediary method; for example, LoadSettingsData(string path) to load the SettingsData file.
        /// </summary>
        public static class SaveAndLoad
        {
            /// <summary>
            /// Loads an object from serialized format using .NET's BinaryFormatter. The method internally catches 
            /// (and quiets) FileNotFoundException, SerializationException and ArgumentNullException. In such cases, 
            /// a null object is returned as an error flag.
            /// </summary>
            /// <returns>Deserialized object or null</returns>
            private static object Load(string path)
            {

                if (path == null)
                    return null;

                try
                {
                    return Common.loadBinaryObjectFromFile(path);
                }
                catch (FileNotFoundException e)
                {
                    Console.WriteLine("SaveAndLoad.Load(), FileNotFoundException: " + e.Message);
                    safeMessageLog(new MessageEvent("SaveAndLoad.Load(), FileNotFoundException: " + e.Message, 0, MessageEvent.MessageTypes.Error));
                }
                catch (SerializationException e)
                {
                    Console.WriteLine("SaveAndLoad.Load(), SerializationException: " + e.Message);
                    safeMessageLog(new MessageEvent("SaveAndLoad.Load(), SerializationException: " + e.Message, 0, MessageEvent.MessageTypes.Error));
                }
                catch (ArgumentNullException e)
                {
                    Console.WriteLine("SaveAndLoad.Load(), IOException: " + e.Message);
                    safeMessageLog(new MessageEvent("SaveAndLoad.Load(), IOException: " + e.Message, 0, MessageEvent.MessageTypes.Error));
                }
                catch (IOException e)
                {
                    Console.WriteLine("SaveAndLoad.Load(), IOException: " + e.Message);
                    safeMessageLog(new MessageEvent("SaveAndLoad.Load(), ArgumentNullException: " + e.Message, 0, MessageEvent.MessageTypes.Error));
                }
                
                return null;
            }



            /// <summary>
            /// Saves an object to the specified path using the .NET BinaryFormatter. In contrast to the Load(string path)
            /// method, Save(...) does NOT internally catch any exceptions. Furthermore, If a file already exists at the target 
            /// path, the method will create a backup.
            /// </summary>
            public static void Save(string path, object obj)
            {
                Save(path, obj, true);
            }

            /// <summary>
            /// Saves an object to the specified path using the .NET BinaryFormatter. In contrast to the Load(string path)
            /// method, Save(...) does NOT internally catch any exceptions. If a file already exists at the target 
            /// path, the method will create a backup only if saveOld File is set to true
            /// </summary>
            /// <param name="path"></param>
            /// <param name="obj"></param>
            /// <param name="saveOldFile"></param>
            public static void Save(string path, object obj, bool saveOldFile)
            {
                BinaryFormatter b = new BinaryFormatter();
                
                

                if( saveOldFile )
                    #region Backup old file
                    if (File.Exists(path)) // Does our target already exist?
                    {
                        // Make sure that the backup folder exists
                        if (!Directory.Exists(FileNameStrings.BackupFolder))
                            Directory.CreateDirectory(FileNameStrings.BackupFolder);

                        string timestamp = DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss-fff");
                        string fileNameOnly = Path.GetFileName(path);
                        string backupFileName = Path.Combine(
                            FileNameStrings.BackupFolder,
                            fileNameOnly + "." + timestamp + ".backup");

                        int suffix = 1;
                        while (File.Exists(backupFileName))
                        {
                            backupFileName = Path.Combine(
                                FileNameStrings.BackupFolder,
                                fileNameOnly + "." + timestamp + "." + suffix + ".backup");
                            suffix++;
                        }

                        File.Copy(path, backupFileName, false);
                    
                        // Acknowledge
                        Console.WriteLine("SaveAndLoad.Save(): Created backup file at " + backupFileName);
                    }
                    #endregion

                // Since we have created a backup, it ought to be okay to clobber the old!
                using (FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    b.Serialize(fs, obj);
                }
            }


            
            /// <summary>
            /// The LoadAllSubclasses(string clientStartupSettingsFileNameParam) method will set ALL subclasses of 
            /// the Storage container based on the information given in the clientStartupSettings file.
            /// </summary>
            /// <param name="clientStartupSettingsFileNameParam">Target ClientStartupSettings filename</param>
            public static void LoadAllSubclasses(string clientStartupSettingsFileNameParam)
            {
                clientStartupSettingsFileName = clientStartupSettingsFileNameParam;

                LoadClientStartupSettings(clientStartupSettingsFileName);
                LoadSettingsData(clientStartupSettings.settingsDataFileName);                
                LoadSequenceDataToStorage(clientStartupSettings.sequenceDataFileName);

                if (Storage.settingsData == null)
                    Storage.settingsData = new SettingsData();

                if (Storage.sequenceData == null)
                    Storage.sequenceData = new SequenceData();
            }

            public static void LoadClientStartupSettings(string path)
            {
                //string targetFile;
                clientStartupSettings = Load(path) as ClientStartupSettings;
                
                if (clientStartupSettings == null) // Failed to load ClientStartupSettings in the first pass. Probably file doesn't exist.
                {
                   /* targetFile =
                        PromptOpenFileDialog("ClientStartupSettings", DefaultNames.Extensions.ClientStartupSettings);

                    //if (targetFile == null) // Null return indicates that user has opted for 'Cancel' i.e. default state
                    //{
                      MessageBox.Show("Proceeding with default ClientStartupSettings!"); */
                        clientStartupSettings = new ClientStartupSettings();

                        // Also, give it the default name
                        clientStartupSettingsFileName = FileNameStrings.DefaultClientStartupSettingsFile;
                    /*}
                    else
                    {
                        clientStartupSettings = Load(targetFile) as ClientStartupSettings;
                        clientStartupSettingsFileName = targetFile;
                    }*/
                }
            }



            public static bool LoadSettingsData(string path)
            {
                if (path == null)
                {
                    path =
                        SharedForms.PromptOpenFileDialog(FileNameStrings.FriendlyNames.ClientSettingsData, FileNameStrings.Extensions.ClientSettingsData);
                }

                object loadedObject = Load(path);
                SettingsData loadedSettings = loadedObject as SettingsData;

#if DEBUG
                if (loadedObject != null && loadedSettings == null)
                {
                    WordGenerator.MainClientForm.instance.handleMessageEvent(
                        WordGenerator.MainClientForm.instance, new MessageEvent("Loaded settings object is not settings data.", 0, MessageEvent.MessageTypes.Debug,
                             MessageEvent.MessageCategories.Unspecified)
                             );
                }
#endif

                if (loadedSettings != null)
                {
                    Storage.settingsData = loadedSettings;
                    WordGenerator.MainClientForm.instance.OpenSettingsFileName = path;
                    return true;
                }
                else
                {
                    return false;
                }
            }

            public static SequenceData LoadSequenceWithFileDialog()
            {
                    string path =
                        SharedForms.PromptOpenFileDialog(FileNameStrings.FriendlyNames.SequenceData, FileNameStrings.Extensions.SequenceData);

                    return  Load(path) as SequenceData;
            }

            public static bool LoadSequenceDataToStorage(string path)
            {

                SequenceData loadMe;

                if (path != null)
                {
                    loadMe = Load(path) as SequenceData;
                }
                else
                {
                    path =
                        SharedForms.PromptOpenFileDialog(FileNameStrings.FriendlyNames.SequenceData, FileNameStrings.Extensions.SequenceData);

                    loadMe = Load(path) as SequenceData;
                }

                if (loadMe != null)
                {
                    Storage.sequenceData = loadMe;
                    clientStartupSettings.AddNewFile(path);
                    WordGenerator.MainClientForm.instance.OpenSequenceFileName = path;
                    return true;
                }
                else
                {
                    return false;
                }
            }
            
            public static void SaveAllSubclasses()
            {
                SaveClientStartupSettings(clientStartupSettingsFileName);
                SaveSettingsData(clientStartupSettings.settingsDataFileName);
                SaveSequenceData(clientStartupSettings.sequenceDataFileName);
            }

            public static void SaveClientStartupSettings()
            {
                Save(AppDomain.CurrentDomain.BaseDirectory + clientStartupSettingsFileName, clientStartupSettings);
            }
            public static void SaveClientStartupSettings(string path)
            {
                Save(path, clientStartupSettings);
            }


            public static void SaveSettingsData(string path)
            {

                if (path == null)
                {
                    path = SharedForms.PromptSaveFile(FileNameStrings.FriendlyNames.ClientSettingsData, FileNameStrings.Extensions.ClientSettingsData);
                    if (path != null)
                    {
                        Save(path, settingsData);
                        WordGenerator.MainClientForm.instance.OpenSettingsFileName = path;
                    }
                }
                if (path != null)
                {
                    Save(path, settingsData);
                    WordGenerator.MainClientForm.instance.OpenSettingsFileName = path;
                }
            }



            public static void SaveSequenceData(string path) {
                SaveSequenceData(path, Storage.sequenceData);
            }

            public static void SaveSequenceData(string path, SequenceData sequence)
            {
                if (path == null)
                {
                    path = SharedForms.PromptSaveFile(FileNameStrings.FriendlyNames.SequenceData, FileNameStrings.Extensions.SequenceData);
                }

                if (path != null)
                {
                    Save(path, sequence);
                    if (sequence == sequenceData)
                        WordGenerator.MainClientForm.instance.OpenSequenceFileName = path;
                    clientStartupSettings.AddNewFile(path);
                }
            }
        }
    }
}
