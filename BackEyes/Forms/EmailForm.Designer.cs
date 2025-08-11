namespace BackEyes.Forms
{
    partial class EmailForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EmailForm));
            groupBoxSettings = new GroupBox();
            txtPort = new TextBox();
            txtAuthCode = new TextBox();
            txtHostname = new TextBox();
            txtSender = new TextBox();
            lblSender = new Label();
            lblPort = new Label();
            lblPassword = new Label();
            lblHostname = new Label();
            groupMessage = new GroupBox();
            btnRemoveMail = new Button();
            btnAttachmentAdd = new Button();
            txtBody = new TextBox();
            txtAttachment = new TextBox();
            txtSubject = new TextBox();
            btnAddMail = new Button();
            cmbReceivers = new ComboBox();
            lblBody = new Label();
            lblAttachment = new Label();
            lblSubject = new Label();
            lblReceivers = new Label();
            btnSave = new Button();
            groupBoxSettings.SuspendLayout();
            groupMessage.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxSettings
            // 
            groupBoxSettings.Controls.Add(txtPort);
            groupBoxSettings.Controls.Add(txtAuthCode);
            groupBoxSettings.Controls.Add(txtHostname);
            groupBoxSettings.Controls.Add(txtSender);
            groupBoxSettings.Controls.Add(lblSender);
            groupBoxSettings.Controls.Add(lblPort);
            groupBoxSettings.Controls.Add(lblPassword);
            groupBoxSettings.Controls.Add(lblHostname);
            groupBoxSettings.Location = new Point(12, 12);
            groupBoxSettings.Name = "groupBoxSettings";
            groupBoxSettings.Size = new Size(390, 164);
            groupBoxSettings.TabIndex = 0;
            groupBoxSettings.TabStop = false;
            groupBoxSettings.Text = "Mail server";
            // 
            // txtPort
            // 
            txtPort.Location = new Point(102, 120);
            txtPort.Name = "txtPort";
            txtPort.Size = new Size(100, 23);
            txtPort.TabIndex = 1;
            // 
            // txtAuthCode
            // 
            txtAuthCode.Location = new Point(102, 91);
            txtAuthCode.Name = "txtAuthCode";
            txtAuthCode.Size = new Size(260, 23);
            txtAuthCode.TabIndex = 6;
            // 
            // txtHostname
            // 
            txtHostname.Location = new Point(102, 60);
            txtHostname.Name = "txtHostname";
            txtHostname.Size = new Size(260, 23);
            txtHostname.TabIndex = 5;
            // 
            // txtSender
            // 
            txtSender.Location = new Point(102, 29);
            txtSender.Name = "txtSender";
            txtSender.Size = new Size(260, 23);
            txtSender.TabIndex = 4;
            // 
            // lblSender
            // 
            lblSender.AutoSize = true;
            lblSender.Location = new Point(38, 32);
            lblSender.Name = "lblSender";
            lblSender.Size = new Size(46, 15);
            lblSender.TabIndex = 3;
            lblSender.Text = "Sender:";
            // 
            // lblPort
            // 
            lblPort.AutoSize = true;
            lblPort.Location = new Point(55, 125);
            lblPort.Name = "lblPort";
            lblPort.Size = new Size(29, 15);
            lblPort.TabIndex = 2;
            lblPort.Text = "Port";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(24, 94);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(60, 15);
            lblPassword.TabIndex = 1;
            lblPassword.Text = "Password:";
            // 
            // lblHostname
            // 
            lblHostname.AutoSize = true;
            lblHostname.Location = new Point(19, 63);
            lblHostname.Name = "lblHostname";
            lblHostname.Size = new Size(65, 15);
            lblHostname.TabIndex = 0;
            lblHostname.Text = "Hostname:";
            // 
            // groupMessage
            // 
            groupMessage.Controls.Add(btnRemoveMail);
            groupMessage.Controls.Add(btnAttachmentAdd);
            groupMessage.Controls.Add(txtBody);
            groupMessage.Controls.Add(txtAttachment);
            groupMessage.Controls.Add(txtSubject);
            groupMessage.Controls.Add(btnAddMail);
            groupMessage.Controls.Add(cmbReceivers);
            groupMessage.Controls.Add(lblBody);
            groupMessage.Controls.Add(lblAttachment);
            groupMessage.Controls.Add(lblSubject);
            groupMessage.Controls.Add(lblReceivers);
            groupMessage.Location = new Point(12, 182);
            groupMessage.Name = "groupMessage";
            groupMessage.Size = new Size(390, 225);
            groupMessage.TabIndex = 1;
            groupMessage.TabStop = false;
            groupMessage.Text = "Message";
            // 
            // btnRemoveMail
            // 
            btnRemoveMail.Location = new Point(359, 27);
            btnRemoveMail.Name = "btnRemoveMail";
            btnRemoveMail.Size = new Size(25, 23);
            btnRemoveMail.TabIndex = 10;
            btnRemoveMail.Text = "";
            btnRemoveMail.UseVisualStyleBackColor = true;
            btnRemoveMail.Click += BtnRemoveMail_Click;
            // 
            // btnAttachmentAdd
            // 
            btnAttachmentAdd.Location = new Point(328, 91);
            btnAttachmentAdd.Name = "btnAttachmentAdd";
            btnAttachmentAdd.Size = new Size(25, 23);
            btnAttachmentAdd.TabIndex = 9;
            btnAttachmentAdd.Text = "...";
            btnAttachmentAdd.UseVisualStyleBackColor = true;
            btnAttachmentAdd.Click += BtnAttachmentAdd_Click;
            // 
            // txtBody
            // 
            txtBody.Location = new Point(102, 123);
            txtBody.Multiline = true;
            txtBody.Name = "txtBody";
            txtBody.Size = new Size(220, 85);
            txtBody.TabIndex = 8;
            // 
            // txtAttachment
            // 
            txtAttachment.Location = new Point(102, 91);
            txtAttachment.Name = "txtAttachment";
            txtAttachment.ReadOnly = true;
            txtAttachment.Size = new Size(220, 23);
            txtAttachment.TabIndex = 7;
            // 
            // txtSubject
            // 
            txtSubject.Location = new Point(102, 59);
            txtSubject.Name = "txtSubject";
            txtSubject.Size = new Size(220, 23);
            txtSubject.TabIndex = 6;
            // 
            // btnAddMail
            // 
            btnAddMail.Location = new Point(328, 27);
            btnAddMail.Name = "btnAddMail";
            btnAddMail.Size = new Size(25, 23);
            btnAddMail.TabIndex = 5;
            btnAddMail.Text = "...";
            btnAddMail.UseVisualStyleBackColor = true;
            btnAddMail.Click += BtnAddMail_Click;
            // 
            // cmbReceivers
            // 
            cmbReceivers.FormattingEnabled = true;
            cmbReceivers.Location = new Point(102, 27);
            cmbReceivers.Name = "cmbReceivers";
            cmbReceivers.Size = new Size(220, 23);
            cmbReceivers.TabIndex = 4;
            // 
            // lblBody
            // 
            lblBody.AutoSize = true;
            lblBody.Location = new Point(47, 123);
            lblBody.Name = "lblBody";
            lblBody.Size = new Size(37, 15);
            lblBody.TabIndex = 3;
            lblBody.Text = "Body:";
            // 
            // lblAttachment
            // 
            lblAttachment.AutoSize = true;
            lblAttachment.Location = new Point(11, 92);
            lblAttachment.Name = "lblAttachment";
            lblAttachment.Size = new Size(73, 15);
            lblAttachment.TabIndex = 2;
            lblAttachment.Text = "Attachment:";
            // 
            // lblSubject
            // 
            lblSubject.AutoSize = true;
            lblSubject.Location = new Point(35, 61);
            lblSubject.Name = "lblSubject";
            lblSubject.Size = new Size(49, 15);
            lblSubject.TabIndex = 1;
            lblSubject.Text = "Subject:";
            // 
            // lblReceivers
            // 
            lblReceivers.AutoSize = true;
            lblReceivers.Location = new Point(25, 30);
            lblReceivers.Name = "lblReceivers";
            lblReceivers.Size = new Size(59, 15);
            lblReceivers.TabIndex = 0;
            lblReceivers.Text = "Receivers:";
            // 
            // btnSave
            // 
            btnSave.Location = new Point(114, 426);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(200, 23);
            btnSave.TabIndex = 2;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += BtnSave_Click;
            // 
            // EmailForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(414, 461);
            Controls.Add(btnSave);
            Controls.Add(groupMessage);
            Controls.Add(groupBoxSettings);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "EmailForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "E-mail";
            groupBoxSettings.ResumeLayout(false);
            groupBoxSettings.PerformLayout();
            groupMessage.ResumeLayout(false);
            groupMessage.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxSettings;
        private Label lblPort;
        private Label lblPassword;
        private Label lblHostname;
        private TextBox txtPort;
        private TextBox txtAuthCode;
        private TextBox txtHostname;
        private TextBox txtSender;
        private Label lblSender;
        private GroupBox groupMessage;
        private Label lblBody;
        private Label lblAttachment;
        private Label lblSubject;
        private Label lblReceivers;
        private ComboBox cmbReceivers;
        private Button btnAddMail;
        private Button btnAttachmentAdd;
        private TextBox txtBody;
        private TextBox txtAttachment;
        private TextBox txtSubject;
        private Button btnSave;
        private Button btnRemoveMail;
    }
}