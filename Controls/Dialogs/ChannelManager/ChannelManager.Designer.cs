namespace WordGenerator.ChannelManager
{
    partial class ChannelManager
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.logicalDevSplitContainer = new System.Windows.Forms.SplitContainer();
            this.logicalDevicesDataGridView = new System.Windows.Forms.DataGridView();
            this.deviceTypeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.deviceIDColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.deviceNameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.deviceDescColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.deviceHardwareChanColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.deleteDeviceButton = new System.Windows.Forms.Button();
            this.editDeviceButton = new System.Windows.Forms.Button();
            this.addDeviceButton = new System.Windows.Forms.Button();
            this.deviceTypeCombo = new System.Windows.Forms.ComboBox();
            this.lblShowDevice = new System.Windows.Forms.Label();
            this.logicalDevSplitContainer.Panel1.SuspendLayout();
            this.logicalDevSplitContainer.Panel2.SuspendLayout();
            this.logicalDevSplitContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.logicalDevicesDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // logicalDevSplitContainer
            // 
            this.logicalDevSplitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.logicalDevSplitContainer.Location = new System.Drawing.Point(0, 0);
            this.logicalDevSplitContainer.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.logicalDevSplitContainer.Name = "logicalDevSplitContainer";
            // 
            // logicalDevSplitContainer.Panel1
            // 
            this.logicalDevSplitContainer.Panel1.Controls.Add(this.logicalDevicesDataGridView);
            // 
            // logicalDevSplitContainer.Panel2
            // 
            this.logicalDevSplitContainer.Panel2.Controls.Add(this.deleteDeviceButton);
            this.logicalDevSplitContainer.Panel2.Controls.Add(this.editDeviceButton);
            this.logicalDevSplitContainer.Panel2.Controls.Add(this.addDeviceButton);
            this.logicalDevSplitContainer.Panel2.Controls.Add(this.deviceTypeCombo);
            this.logicalDevSplitContainer.Panel2.Controls.Add(this.lblShowDevice);
            this.logicalDevSplitContainer.Size = new System.Drawing.Size(1123, 661);
            this.logicalDevSplitContainer.SplitterDistance = 926;
            this.logicalDevSplitContainer.SplitterWidth = 5;
            this.logicalDevSplitContainer.TabIndex = 1;
            // 
            // logicalDevicesDataGridView
            // 
            this.logicalDevicesDataGridView.AllowUserToAddRows = false;
            this.logicalDevicesDataGridView.AllowUserToDeleteRows = false;
            this.logicalDevicesDataGridView.AllowUserToOrderColumns = true;
            this.logicalDevicesDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.logicalDevicesDataGridView.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
            this.logicalDevicesDataGridView.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.logicalDevicesDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.logicalDevicesDataGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.deviceTypeColumn,
            this.deviceIDColumn,
            this.deviceNameColumn,
            this.deviceDescColumn,
            this.deviceHardwareChanColumn});
            this.logicalDevicesDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.logicalDevicesDataGridView.GridColor = System.Drawing.Color.Black;
            this.logicalDevicesDataGridView.Location = new System.Drawing.Point(0, 0);
            this.logicalDevicesDataGridView.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.logicalDevicesDataGridView.MultiSelect = false;
            this.logicalDevicesDataGridView.Name = "logicalDevicesDataGridView";
            this.logicalDevicesDataGridView.ReadOnly = true;
            this.logicalDevicesDataGridView.RowHeadersVisible = false;
            this.logicalDevicesDataGridView.RowHeadersWidth = 51;
            this.logicalDevicesDataGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.logicalDevicesDataGridView.Size = new System.Drawing.Size(926, 661);
            this.logicalDevicesDataGridView.TabIndex = 0;
            this.logicalDevicesDataGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.logicalDevicesDataGridView_CellContentClick);
            // 
            // deviceTypeColumn
            // 
            this.deviceTypeColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.deviceTypeColumn.FillWeight = 126.9036F;
            this.deviceTypeColumn.HeaderText = "Type";
            this.deviceTypeColumn.MinimumWidth = 6;
            this.deviceTypeColumn.Name = "deviceTypeColumn";
            this.deviceTypeColumn.ReadOnly = true;
            this.deviceTypeColumn.Width = 68;
            // 
            // deviceIDColumn
            // 
            this.deviceIDColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.deviceIDColumn.FillWeight = 93.27411F;
            this.deviceIDColumn.HeaderText = "Logical ID";
            this.deviceIDColumn.MinimumWidth = 6;
            this.deviceIDColumn.Name = "deviceIDColumn";
            this.deviceIDColumn.ReadOnly = true;
            this.deviceIDColumn.Width = 116;
            // 
            // deviceNameColumn
            // 
            this.deviceNameColumn.FillWeight = 93.27411F;
            this.deviceNameColumn.HeaderText = "Name";
            this.deviceNameColumn.MinimumWidth = 6;
            this.deviceNameColumn.Name = "deviceNameColumn";
            this.deviceNameColumn.ReadOnly = true;
            // 
            // deviceDescColumn
            // 
            this.deviceDescColumn.FillWeight = 93.27411F;
            this.deviceDescColumn.HeaderText = "Description";
            this.deviceDescColumn.MinimumWidth = 6;
            this.deviceDescColumn.Name = "deviceDescColumn";
            this.deviceDescColumn.ReadOnly = true;
            // 
            // deviceHardwareChanColumn
            // 
            this.deviceHardwareChanColumn.FillWeight = 93.27411F;
            this.deviceHardwareChanColumn.HeaderText = "Hardware Channel";
            this.deviceHardwareChanColumn.MinimumWidth = 6;
            this.deviceHardwareChanColumn.Name = "deviceHardwareChanColumn";
            this.deviceHardwareChanColumn.ReadOnly = true;
            // 
            // deleteDeviceButton
            // 
            this.deleteDeviceButton.Location = new System.Drawing.Point(11, 141);
            this.deleteDeviceButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.deleteDeviceButton.Name = "deleteDeviceButton";
            this.deleteDeviceButton.Size = new System.Drawing.Size(161, 27);
            this.deleteDeviceButton.TabIndex = 4;
            this.deleteDeviceButton.Text = "Delete";
            this.deleteDeviceButton.UseVisualStyleBackColor = true;
            this.deleteDeviceButton.Click += new System.EventHandler(this.deleteDeviceButton_Click);
            // 
            // editDeviceButton
            // 
            this.editDeviceButton.Location = new System.Drawing.Point(11, 106);
            this.editDeviceButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.editDeviceButton.Name = "editDeviceButton";
            this.editDeviceButton.Size = new System.Drawing.Size(161, 27);
            this.editDeviceButton.TabIndex = 3;
            this.editDeviceButton.Text = "Edit";
            this.editDeviceButton.UseVisualStyleBackColor = true;
            this.editDeviceButton.Click += new System.EventHandler(this.editDeviceButton_Click);
            // 
            // addDeviceButton
            // 
            this.addDeviceButton.Location = new System.Drawing.Point(11, 72);
            this.addDeviceButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.addDeviceButton.Name = "addDeviceButton";
            this.addDeviceButton.Size = new System.Drawing.Size(161, 27);
            this.addDeviceButton.TabIndex = 2;
            this.addDeviceButton.Text = "Add Logical Device";
            this.addDeviceButton.UseVisualStyleBackColor = true;
            this.addDeviceButton.Click += new System.EventHandler(this.addDeviceButton_Click);
            // 
            // deviceTypeCombo
            // 
            this.deviceTypeCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.deviceTypeCombo.FormattingEnabled = true;
            this.deviceTypeCombo.Location = new System.Drawing.Point(11, 27);
            this.deviceTypeCombo.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.deviceTypeCombo.Name = "deviceTypeCombo";
            this.deviceTypeCombo.Size = new System.Drawing.Size(160, 23);
            this.deviceTypeCombo.TabIndex = 1;
            this.deviceTypeCombo.SelectedIndexChanged += new System.EventHandler(this.deviceTypeCombo_SelectedIndexChanged);
            // 
            // lblShowDevice
            // 
            this.lblShowDevice.AutoSize = true;
            this.lblShowDevice.Location = new System.Drawing.Point(7, 8);
            this.lblShowDevice.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblShowDevice.Name = "lblShowDevice";
            this.lblShowDevice.Size = new System.Drawing.Size(143, 15);
            this.lblShowDevice.TabIndex = 0;
            this.lblShowDevice.Text = "Show device type:";
            // 
            // ChannelManager
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1123, 661);
            this.Controls.Add(this.logicalDevSplitContainer);
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "ChannelManager";
            this.Text = "ChannelManager";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.ChannelManager_FormClosing);
            this.Load += new System.EventHandler(this.ChannelManager_Load);
            this.logicalDevSplitContainer.Panel1.ResumeLayout(false);
            this.logicalDevSplitContainer.Panel2.ResumeLayout(false);
            this.logicalDevSplitContainer.Panel2.PerformLayout();
            this.logicalDevSplitContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.logicalDevicesDataGridView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer logicalDevSplitContainer;
        private System.Windows.Forms.DataGridView logicalDevicesDataGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn deviceTypeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn deviceIDColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn deviceNameColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn deviceDescColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn deviceHardwareChanColumn;
        private System.Windows.Forms.Button deleteDeviceButton;
        private System.Windows.Forms.Button editDeviceButton;
        private System.Windows.Forms.Button addDeviceButton;
        private System.Windows.Forms.ComboBox deviceTypeCombo;
        private System.Windows.Forms.Label lblShowDevice;

    }
}