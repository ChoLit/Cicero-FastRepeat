namespace WordGenerator
{
    partial class RunForm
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
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.stopButton = new System.Windows.Forms.Button();
            this.closeButton = new System.Windows.Forms.Button();
            this.timeLabel = new System.Windows.Forms.Label();
            this.stepLabel = new System.Windows.Forms.Label();
            this.durationLabel = new System.Windows.Forms.Label();
            this.runAgainButton = new System.Windows.Forms.Button();
            this.fortuneCookieLabel = new System.Windows.Forms.Label();
            this.abortAfterThis = new System.Windows.Forms.CheckBox();
            this.savingWarning = new System.Windows.Forms.Label();
            this.showVariablePreviewCheckbox = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // progressBar
            // 
            this.progressBar.Location = new System.Drawing.Point(64, 392);
            this.progressBar.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(636, 27);
            this.progressBar.Step = 1;
            this.progressBar.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.progressBar.TabIndex = 0;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(16, 24);
            this.textBox1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.ReadOnly = true;
            this.textBox1.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBox1.Size = new System.Drawing.Size(727, 361);
            this.textBox1.TabIndex = 1;
            this.textBox1.Click += new System.EventHandler(this.textBox1_Click);
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // stopButton
            // 
            this.stopButton.Location = new System.Drawing.Point(68, 465);
            this.stopButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.stopButton.Name = "stopButton";
            this.stopButton.Size = new System.Drawing.Size(120, 51);
            this.stopButton.TabIndex = 2;
            this.stopButton.Text = "Abort  (A, ESC)";
            this.stopButton.UseVisualStyleBackColor = true;
            this.stopButton.Click += new System.EventHandler(this.stopButton_Click);
            // 
            // closeButton
            // 
            this.closeButton.Location = new System.Drawing.Point(569, 465);
            this.closeButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.closeButton.Name = "closeButton";
            this.closeButton.Size = new System.Drawing.Size(131, 51);
            this.closeButton.TabIndex = 3;
            this.closeButton.Text = "Close  (C, Space)";
            this.closeButton.UseVisualStyleBackColor = true;
            this.closeButton.Click += new System.EventHandler(this.closeButton_Click);
            // 
            // timeLabel
            // 
            this.timeLabel.AutoSize = true;
            this.timeLabel.Location = new System.Drawing.Point(60, 429);
            this.timeLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.timeLabel.Name = "timeLabel";
            this.timeLabel.Size = new System.Drawing.Size(0, 15);
            this.timeLabel.TabIndex = 4;
            // 
            // stepLabel
            // 
            this.stepLabel.AutoSize = true;
            this.stepLabel.Location = new System.Drawing.Point(361, 429);
            this.stepLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.stepLabel.Name = "stepLabel";
            this.stepLabel.Size = new System.Drawing.Size(0, 15);
            this.stepLabel.TabIndex = 5;
            // 
            // durationLabel
            // 
            this.durationLabel.AutoSize = true;
            this.durationLabel.Location = new System.Drawing.Point(663, 429);
            this.durationLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.durationLabel.Name = "durationLabel";
            this.durationLabel.Size = new System.Drawing.Size(0, 15);
            this.durationLabel.TabIndex = 6;
            // 
            // runAgainButton
            // 
            this.runAgainButton.Location = new System.Drawing.Point(295, 466);
            this.runAgainButton.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.runAgainButton.Name = "runAgainButton";
            this.runAgainButton.Size = new System.Drawing.Size(139, 50);
            this.runAgainButton.TabIndex = 7;
            this.runAgainButton.Text = "Run Again  (R, F9)";
            this.runAgainButton.UseVisualStyleBackColor = true;
            this.runAgainButton.Click += new System.EventHandler(this.runAgainButton_Click);
            // 
            // fortuneCookieLabel
            // 
            this.fortuneCookieLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fortuneCookieLabel.Location = new System.Drawing.Point(64, 538);
            this.fortuneCookieLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.fortuneCookieLabel.Name = "fortuneCookieLabel";
            this.fortuneCookieLabel.Size = new System.Drawing.Size(636, 140);
            this.fortuneCookieLabel.TabIndex = 8;
            // 
            // abortAfterThis
            // 
            this.abortAfterThis.AutoSize = true;
            this.abortAfterThis.Location = new System.Drawing.Point(192, 474);
            this.abortAfterThis.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.abortAfterThis.Name = "abortAfterThis";
            this.abortAfterThis.Size = new System.Drawing.Size(125, 34);
            this.abortAfterThis.TabIndex = 9;
            this.abortAfterThis.Text = "Abort after \r\nthis run";
            this.abortAfterThis.UseVisualStyleBackColor = true;
            this.abortAfterThis.Visible = false;
            // 
            // savingWarning
            // 
            this.savingWarning.AutoSize = true;
            this.savingWarning.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.savingWarning.ForeColor = System.Drawing.Color.Red;
            this.savingWarning.Location = new System.Drawing.Point(288, 692);
            this.savingWarning.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.savingWarning.Name = "savingWarning";
            this.savingWarning.Size = new System.Drawing.Size(192, 31);
            this.savingWarning.TabIndex = 10;
            this.savingWarning.Text = "NOT SAVING";
            this.savingWarning.Visible = false;
            // 
            // showVariablePreviewCheckbox
            // 
            this.showVariablePreviewCheckbox.Location = new System.Drawing.Point(448, 455);
            this.showVariablePreviewCheckbox.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.showVariablePreviewCheckbox.Name = "showVariablePreviewCheckbox";
            this.showVariablePreviewCheckbox.Size = new System.Drawing.Size(120, 76);
            this.showVariablePreviewCheckbox.TabIndex = 11;
            this.showVariablePreviewCheckbox.Text = "Variable preview";
            this.showVariablePreviewCheckbox.UseVisualStyleBackColor = true;
            this.showVariablePreviewCheckbox.CheckedChanged += new System.EventHandler(this.showVariablePreviewCheckbox_CheckedChanged);
            // 
            // RunForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(760, 732);
            this.Controls.Add(this.showVariablePreviewCheckbox);
            this.Controls.Add(this.savingWarning);
            this.Controls.Add(this.abortAfterThis);
            this.Controls.Add(this.fortuneCookieLabel);
            this.Controls.Add(this.runAgainButton);
            this.Controls.Add(this.durationLabel);
            this.Controls.Add(this.stepLabel);
            this.Controls.Add(this.timeLabel);
            this.Controls.Add(this.closeButton);
            this.Controls.Add(this.stopButton);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.progressBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "RunForm";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Run Controller";
            this.Activated += new System.EventHandler(this.RunForm_Activated);
            this.Deactivate += new System.EventHandler(this.RunForm_Deactivate);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.RunForm_FormClosing);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button stopButton;
        private System.Windows.Forms.Button closeButton;
        private System.Windows.Forms.Label timeLabel;
        private System.Windows.Forms.Label stepLabel;
        private System.Windows.Forms.Label durationLabel;
        private System.Windows.Forms.Button runAgainButton;
        private System.Windows.Forms.Label fortuneCookieLabel;
        private System.Windows.Forms.CheckBox abortAfterThis;
        private System.Windows.Forms.Label savingWarning;
        private System.Windows.Forms.CheckBox showVariablePreviewCheckbox;
    }
}
