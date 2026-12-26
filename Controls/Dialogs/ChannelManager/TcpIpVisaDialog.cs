using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.ComponentModel;
using System.Windows.Forms;
using DataStructures;

namespace WordGenerator.ChannelManager
{
    internal sealed class TcpIpVisaDialog : Form
    {
        private readonly ComboBox server = new ComboBox();
        private readonly ComboBox resource = new ComboBox();
        private readonly Label status = new Label();
        private readonly Button test = new Button();
        private readonly Button ok = new Button();
        private readonly object original;
        private HardwareChannel result;

        internal static Button Attach(Form owner, ComboBox channels, object original)
        {
            Button button = new Button {
                Text = "TCP/IP VISA...", Visible = false, Width = channels.Width,
                Height = channels.Height + 5, Left = channels.Left, Top = channels.Bottom + 8
            };
            channels.DropDownWidth = 500;
            button.Click += delegate {
                using (var dialog = new TcpIpVisaDialog(channels, original))
                    if (dialog.ShowDialog(owner) == DialogResult.OK)
                        RestoreSelection(channels, dialog.result);
            };
            owner.Controls.Add(button);
            return button;
        }

        internal static void RestoreSelection(ComboBox channels, object channel)
        {
            if (ReferenceEquals(channel, null)) return;
            if (!channels.Items.Contains(channel))
                channels.Items.Add(channel);
            channels.SelectedItem = channel;
        }

        internal TcpIpVisaDialog(ComboBox channels, object original)
        {
            this.original = original;
            Text = "TCP/IP VISA";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(510, 210);
            Controls.Add(new Label { Text = "Atticus server", AutoSize = true, Location = new Point(12, 18) });
            Controls.Add(new Label { Text = "VISA resource", AutoSize = true, Location = new Point(12, 53) });
            server.SetBounds(118, 14, 376, 24);
            resource.SetBounds(118, 49, 376, 24);
            status.SetBounds(12, 86, 482, 72);
            status.Text = "TCPIP0::192.168.1.50::inst0::INSTR\r\nTCPIP0::192.168.1.50::5025::SOCKET\r\nRegister on Atticus in NI MAX or TcpIpVisaResources.";
            foreach (ServerInfo info in Storage.settingsData.serverManager.Servers)
                if (!String.IsNullOrEmpty(info.ServerName) && !server.Items.Contains(info.ServerName))
                    server.Items.Add(info.ServerName);
            if (server.Items.Count == 1) server.SelectedIndex = 0;
            foreach (object item in channels.Items)
            {
                if (!(item is HardwareChannel)) continue;
                HardwareChannel channel = (HardwareChannel)item;
                if (channel.DeviceName != "TCPIP") continue;
                if (!resource.Items.Contains(channel.ChannelName)) resource.Items.Add(channel.ChannelName);
                if (channels.SelectedItem == item)
                {
                    server.Text = channel.ServerName;
                    resource.Text = channel.ChannelName;
                }
            }
            test.Text = "Test local *IDN?";
            test.SetBounds(12, 168, 160, 28);
            test.Click += TestLocal;
            ok.Text = "OK";
            ok.SetBounds(316, 168, 85, 28);
            ok.Click += Save;
            Button cancel = new Button { Text = "Cancel", DialogResult = DialogResult.Cancel };
            cancel.SetBounds(409, 168, 85, 28);
            Controls.AddRange(new Control[] { server, resource, status, test, ok, cancel });
            AcceptButton = ok;
            CancelButton = cancel;
        }


        private void Save(object sender, EventArgs e)
        {
            try
            {
                string name = server.Text.Trim();
                if (name.Length == 0) throw new ArgumentException("Enter the Atticus server name.");
                var channel = new HardwareChannel(name, "TCPIP", TcpIpVisaResource.Normalize(resource.Text),
                    "TCP/IP VISA", HardwareChannel.HardwareConstants.ChannelTypes.rs232);
                if (!channel.Equals(original) && Storage.settingsData.logicalChannelManager.AssignedHardwareChannels.Contains(channel))
                    throw new ArgumentException("This VISA resource is already assigned.");
                result = channel;
                DialogResult = DialogResult.OK;
            }
            catch (ArgumentException ex) { status.Text = ex.Message; }
        }

        private void TestLocal(object sender, EventArgs e)
        {
            try
            {
                string address = TcpIpVisaResource.Normalize(resource.Text);
                test.Enabled = ok.Enabled = resource.Enabled = false;
                status.Text = "Querying from this PC...";
                var worker = new BackgroundWorker();
                worker.DoWork += delegate(object source, DoWorkEventArgs args) { args.Result = Identify(address); };
                worker.RunWorkerCompleted += delegate(object source, RunWorkerCompletedEventArgs args) {
                    worker.Dispose();
                    if (IsDisposed) return;
                    status.Text = args.Error == null ? (string)args.Result : args.Error.Message;
                    test.Enabled = ok.Enabled = resource.Enabled = true;
                };
                worker.RunWorkerAsync();
            }
            catch (Exception ex) {
                status.Text = ex.Message;
                test.Enabled = ok.Enabled = resource.Enabled = true;
            }
        }

        private static void Check(int code)
        {
            if (code < 0) throw new InvalidOperationException("VISA error 0x" + code.ToString("X8"));
        }

        private static string Identify(string address)
        {
            uint manager = 0, session = 0, count;
            try
            {
                Check(viOpenDefaultRM(out manager));
                Check(viOpen(manager, address, 0, 2500, out session));
                Check(viSetAttribute(session, 0x3FFF001A, 2500)); // VI_ATTR_TMO_VALUE
                Check(viSetAttribute(session, 0x3FFF0018, 10));   // VI_ATTR_TERMCHAR
                Check(viSetAttribute(session, 0x3FFF0038, 1));    // VI_ATTR_TERMCHAR_EN
                byte[] query = Encoding.ASCII.GetBytes("*IDN?\n");
                Check(viWrite(session, query, (uint)query.Length, out count));
                if (count != query.Length) throw new InvalidOperationException("Incomplete VISA write.");
                byte[] data = new byte[1024];
                Check(viRead(session, data, (uint)data.Length, out count));
                return Encoding.ASCII.GetString(data, 0, (int)count).Trim();
            }
            finally
            {
                if (session != 0) viClose(session);
                if (manager != 0) viClose(manager);
            }
        }

        [DllImport("visa32.dll")] private static extern int viOpenDefaultRM(out uint manager);
        [DllImport("visa32.dll")] private static extern int viOpen(uint manager, string address, uint mode, uint timeout, out uint session);
        [DllImport("visa32.dll")] private static extern int viSetAttribute(uint session, uint attr, uint value);
        [DllImport("visa32.dll")] private static extern int viWrite(uint session, byte[] data, uint size, out uint count);
        [DllImport("visa32.dll")] private static extern int viRead(uint session, [Out] byte[] data, uint size, out uint count);
        [DllImport("visa32.dll")] private static extern int viClose(uint session);
    }
}
