namespace BackEyes.Forms
{
    partial class AlertForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AlertForm));
            groupBoxAlert = new GroupBox();
            chkStartup = new CheckBox();
            lblStartup = new Label();
            btnBrowseFile = new Button();
            txtLogFile = new TextBox();
            lblMinutes = new Label();
            txtDescription = new TextBox();
            numericInterval = new NumericUpDown();
            dateTimePickerEnd = new DateTimePicker();
            dateTimePickerStart = new DateTimePicker();
            txtTitle = new TextBox();
            lblLogFile = new Label();
            lblDescription = new Label();
            lblInterval = new Label();
            lblEndTime = new Label();
            lblStartTime = new Label();
            lblTitle = new Label();
            groupBoxMail = new GroupBox();
            btnMailDelete = new Button();
            btnMailEdit = new Button();
            lblMail = new Label();
            btnMail = new Button();
            groupBoxLink = new GroupBox();
            lblLink = new Label();
            btnLink = new Button();
            btnSave = new Button();
            btnRemoveLink = new Button();
            groupBoxAlert.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericInterval).BeginInit();
            groupBoxMail.SuspendLayout();
            groupBoxLink.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxAlert
            // 
            groupBoxAlert.Controls.Add(chkStartup);
            groupBoxAlert.Controls.Add(lblStartup);
            groupBoxAlert.Controls.Add(btnBrowseFile);
            groupBoxAlert.Controls.Add(txtLogFile);
            groupBoxAlert.Controls.Add(lblMinutes);
            groupBoxAlert.Controls.Add(txtDescription);
            groupBoxAlert.Controls.Add(numericInterval);
            groupBoxAlert.Controls.Add(dateTimePickerEnd);
            groupBoxAlert.Controls.Add(dateTimePickerStart);
            groupBoxAlert.Controls.Add(txtTitle);
            groupBoxAlert.Controls.Add(lblLogFile);
            groupBoxAlert.Controls.Add(lblDescription);
            groupBoxAlert.Controls.Add(lblInterval);
            groupBoxAlert.Controls.Add(lblEndTime);
            groupBoxAlert.Controls.Add(lblStartTime);
            groupBoxAlert.Controls.Add(lblTitle);
            groupBoxAlert.Location = new Point(12, 12);
            groupBoxAlert.Name = "groupBoxAlert";
            groupBoxAlert.Size = new Size(370, 300);
            groupBoxAlert.TabIndex = 0;
            groupBoxAlert.TabStop = false;
            groupBoxAlert.Text = "Settings";
            // 
            // chkStartup
            // 
            chkStartup.AutoSize = true;
            chkStartup.Location = new Point(94, 265);
            chkStartup.Name = "chkStartup";
            chkStartup.Size = new Size(15, 14);
            chkStartup.TabIndex = 15;
            chkStartup.UseVisualStyleBackColor = true;
            // 
            // lblStartup
            // 
            lblStartup.AutoSize = true;
            lblStartup.Location = new Point(18, 264);
            lblStartup.Name = "lblStartup";
            lblStartup.Size = new Size(55, 15);
            lblStartup.TabIndex = 14;
            lblStartup.Text = "Start run:";
            // 
            // btnBrowseFile
            // 
            btnBrowseFile.Location = new Point(336, 223);
            btnBrowseFile.Name = "btnBrowseFile";
            btnBrowseFile.Size = new Size(30, 23);
            btnBrowseFile.TabIndex = 13;
            btnBrowseFile.Text = "...";
            btnBrowseFile.UseVisualStyleBackColor = true;
            btnBrowseFile.Click += BtnBrowseFile;
            // 
            // txtLogFile
            // 
            txtLogFile.Location = new Point(94, 223);
            txtLogFile.Name = "txtLogFile";
            txtLogFile.ReadOnly = true;
            txtLogFile.Size = new Size(236, 23);
            txtLogFile.TabIndex = 12;
            // 
            // lblMinutes
            // 
            lblMinutes.AutoSize = true;
            lblMinutes.Location = new Point(202, 124);
            lblMinutes.Name = "lblMinutes";
            lblMinutes.Size = new Size(31, 15);
            lblMinutes.TabIndex = 11;
            lblMinutes.Text = "min.";
            // 
            // txtDescription
            // 
            txtDescription.AcceptsReturn = true;
            txtDescription.Location = new Point(94, 154);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(236, 60);
            txtDescription.TabIndex = 10;
            // 
            // numericInterval
            // 
            numericInterval.Increment = new decimal(new int[] { 5, 0, 0, 0 });
            numericInterval.Location = new Point(96, 122);
            numericInterval.Maximum = new decimal(new int[] { 60, 0, 0, 0 });
            numericInterval.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            numericInterval.Name = "numericInterval";
            numericInterval.Size = new Size(100, 23);
            numericInterval.TabIndex = 9;
            numericInterval.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // dateTimePickerEnd
            // 
            dateTimePickerEnd.CustomFormat = "HH:mm";
            dateTimePickerEnd.Format = DateTimePickerFormat.Custom;
            dateTimePickerEnd.Location = new Point(96, 90);
            dateTimePickerEnd.Name = "dateTimePickerEnd";
            dateTimePickerEnd.ShowUpDown = true;
            dateTimePickerEnd.Size = new Size(100, 23);
            dateTimePickerEnd.TabIndex = 8;
            // 
            // dateTimePickerStart
            // 
            dateTimePickerStart.CustomFormat = "HH:mm";
            dateTimePickerStart.Format = DateTimePickerFormat.Custom;
            dateTimePickerStart.Location = new Point(96, 58);
            dateTimePickerStart.Name = "dateTimePickerStart";
            dateTimePickerStart.ShowUpDown = true;
            dateTimePickerStart.Size = new Size(100, 23);
            dateTimePickerStart.TabIndex = 7;
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(96, 26);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(234, 23);
            txtTitle.TabIndex = 6;
            // 
            // lblLogFile
            // 
            lblLogFile.AutoSize = true;
            lblLogFile.Location = new Point(18, 227);
            lblLogFile.Name = "lblLogFile";
            lblLogFile.Size = new Size(49, 15);
            lblLogFile.TabIndex = 5;
            lblLogFile.Text = "Log file:";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(18, 151);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(70, 15);
            lblDescription.TabIndex = 4;
            lblDescription.Text = "Description:";
            // 
            // lblInterval
            // 
            lblInterval.AutoSize = true;
            lblInterval.Location = new Point(18, 121);
            lblInterval.Name = "lblInterval";
            lblInterval.Size = new Size(49, 15);
            lblInterval.TabIndex = 3;
            lblInterval.Text = "Interval:";
            // 
            // lblEndTime
            // 
            lblEndTime.AutoSize = true;
            lblEndTime.Location = new Point(18, 91);
            lblEndTime.Name = "lblEndTime";
            lblEndTime.Size = new Size(57, 15);
            lblEndTime.TabIndex = 2;
            lblEndTime.Text = "End time:";
            // 
            // lblStartTime
            // 
            lblStartTime.AutoSize = true;
            lblStartTime.Location = new Point(18, 61);
            lblStartTime.Name = "lblStartTime";
            lblStartTime.Size = new Size(61, 15);
            lblStartTime.TabIndex = 1;
            lblStartTime.Text = "Start time:";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(18, 31);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(33, 15);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Title:";
            // 
            // groupBoxMail
            // 
            groupBoxMail.Controls.Add(btnMailDelete);
            groupBoxMail.Controls.Add(btnMailEdit);
            groupBoxMail.Controls.Add(lblMail);
            groupBoxMail.Controls.Add(btnMail);
            groupBoxMail.Location = new Point(12, 318);
            groupBoxMail.Name = "groupBoxMail";
            groupBoxMail.Size = new Size(370, 100);
            groupBoxMail.TabIndex = 1;
            groupBoxMail.TabStop = false;
            groupBoxMail.Text = "E-mail";
            // 
            // btnMailDelete
            // 
            btnMailDelete.Location = new Point(308, 39);
            btnMailDelete.Name = "btnMailDelete";
            btnMailDelete.Size = new Size(30, 23);
            btnMailDelete.TabIndex = 3;
            btnMailDelete.Text = "";
            btnMailDelete.UseVisualStyleBackColor = true;
            btnMailDelete.Click += BtnMailDelete_Click;
            // 
            // btnMailEdit
            // 
            btnMailEdit.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnMailEdit.Location = new Point(272, 39);
            btnMailEdit.Name = "btnMailEdit";
            btnMailEdit.Size = new Size(30, 23);
            btnMailEdit.TabIndex = 2;
            btnMailEdit.Text = "\t";
            btnMailEdit.UseVisualStyleBackColor = true;
            btnMailEdit.Click += BtnMailEdit_Click;
            // 
            // lblMail
            // 
            lblMail.AutoSize = true;
            lblMail.Location = new Point(135, 65);
            lblMail.Name = "lblMail";
            lblMail.Size = new Size(98, 15);
            lblMail.TabIndex = 1;
            lblMail.Text = "No mail selected.";
            // 
            // btnMail
            // 
            btnMail.Location = new Point(96, 39);
            btnMail.Name = "btnMail";
            btnMail.Size = new Size(170, 23);
            btnMail.TabIndex = 0;
            btnMail.Text = "Add mail";
            btnMail.UseVisualStyleBackColor = true;
            btnMail.Click += BtnAddMail_Click;
            // 
            // groupBoxLink
            // 
            groupBoxLink.Controls.Add(btnRemoveLink);
            groupBoxLink.Controls.Add(lblLink);
            groupBoxLink.Controls.Add(btnLink);
            groupBoxLink.Location = new Point(12, 424);
            groupBoxLink.Name = "groupBoxLink";
            groupBoxLink.Size = new Size(370, 100);
            groupBoxLink.TabIndex = 2;
            groupBoxLink.TabStop = false;
            groupBoxLink.Text = "Link";
            // 
            // lblLink
            // 
            lblLink.AutoSize = true;
            lblLink.Location = new Point(135, 66);
            lblLink.Name = "lblLink";
            lblLink.Size = new Size(94, 15);
            lblLink.TabIndex = 1;
            lblLink.Text = "No link selected.";
            // 
            // btnLink
            // 
            btnLink.Location = new Point(96, 40);
            btnLink.Name = "btnLink";
            btnLink.Size = new Size(170, 23);
            btnLink.TabIndex = 0;
            btnLink.Text = "Add link";
            btnLink.UseVisualStyleBackColor = true;
            btnLink.Click += BtnAddLink_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(108, 530);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(170, 23);
            btnSave.TabIndex = 3;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += BtnSave_Click;
            // 
            // btnRemoveLink
            // 
            btnRemoveLink.Location = new Point(272, 40);
            btnRemoveLink.Name = "btnRemoveLink";
            btnRemoveLink.Size = new Size(30, 23);
            btnRemoveLink.TabIndex = 2;
            btnRemoveLink.Text = "";
            btnRemoveLink.UseVisualStyleBackColor = true;
            btnRemoveLink.Click += BtnRemoveLink_Click;
            // 
            // AlertForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(394, 561);
            Controls.Add(btnSave);
            Controls.Add(groupBoxLink);
            Controls.Add(groupBoxMail);
            Controls.Add(groupBoxAlert);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "AlertForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Alert";
            groupBoxAlert.ResumeLayout(false);
            groupBoxAlert.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericInterval).EndInit();
            groupBoxMail.ResumeLayout(false);
            groupBoxMail.PerformLayout();
            groupBoxLink.ResumeLayout(false);
            groupBoxLink.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxAlert;
        private Label lblLogFile;
        private Label lblDescription;
        private Label lblInterval;
        private Label lblEndTime;
        private Label lblStartTime;
        private Label lblTitle;
        private TextBox txtTitle;
        private DateTimePicker dateTimePickerEnd;
        private DateTimePicker dateTimePickerStart;
        private NumericUpDown numericInterval;
        private TextBox txtDescription;
        private TextBox txtLogFile;
        private Label lblMinutes;
        private Button btnBrowseFile;
        private GroupBox groupBoxMail;
        private Button btnMail;
        private Button btnMailDelete;
        private Button btnMailEdit;
        private Label lblMail;
        private GroupBox groupBoxLink;
        private Button btnLink;
        private Label lblLink;
        private Button btnSave;
        private CheckBox chkStartup;
        private Label lblStartup;
        private Button btnRemoveLink;
    }
}