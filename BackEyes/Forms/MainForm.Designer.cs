namespace BackEyes.Forms
{
    partial class MainForm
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            listBoxAlerts = new ListBox();
            btnCreate = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            btnStart = new Button();
            btnStop = new Button();
            notifyIcon1 = new NotifyIcon(components);
            SuspendLayout();
            // 
            // listBoxAlerts
            // 
            listBoxAlerts.FormattingEnabled = true;
            listBoxAlerts.ItemHeight = 15;
            listBoxAlerts.Location = new Point(12, 12);
            listBoxAlerts.Name = "listBoxAlerts";
            listBoxAlerts.Size = new Size(340, 139);
            listBoxAlerts.TabIndex = 0;
            listBoxAlerts.SelectedValueChanged += ListBoxAlerts_SelectedValueChanged;
            // 
            // btnCreate
            // 
            btnCreate.Location = new Point(358, 13);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(167, 30);
            btnCreate.TabIndex = 1;
            btnCreate.Text = "Create";
            btnCreate.UseVisualStyleBackColor = true;
            btnCreate.Click += BtnCreate_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(358, 49);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(167, 30);
            btnEdit.TabIndex = 2;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += BtnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(358, 86);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(167, 30);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += BtnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(358, 122);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(167, 30);
            btnClear.TabIndex = 4;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += BtnClear_Click;
            // 
            // btnStart
            // 
            btnStart.Location = new Point(12, 157);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(167, 30);
            btnStart.TabIndex = 5;
            btnStart.Text = "Start";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += BtnStart_Click;
            // 
            // btnStop
            // 
            btnStop.Enabled = false;
            btnStop.Location = new Point(185, 157);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(167, 30);
            btnStop.TabIndex = 6;
            btnStop.Text = "Stop";
            btnStop.UseVisualStyleBackColor = true;
            btnStop.Click += BtnStop_Click;
            // 
            // notifyIcon1
            // 
            notifyIcon1.BalloonTipIcon = ToolTipIcon.Warning;
            notifyIcon1.Icon = (Icon)resources.GetObject("notifyIcon1.Icon");
            notifyIcon1.Text = "notifyIcon1";
            notifyIcon1.Visible = true;
            notifyIcon1.MouseClick += NotifyIcon_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(534, 199);
            Controls.Add(btnStop);
            Controls.Add(btnStart);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnCreate);
            Controls.Add(listBoxAlerts);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Back Eyes";
            Resize += Form_Resize;
            ResumeLayout(false);
        }

        #endregion

        private ListBox listBoxAlerts;
        private Button btnCreate;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnClear;
        private Button btnStart;
        private Button btnStop;
        private NotifyIcon notifyIcon1;
    }
}