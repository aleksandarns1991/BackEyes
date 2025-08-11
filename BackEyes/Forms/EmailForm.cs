using BackEyes.Models;
using Microsoft.VisualBasic;
using System.Data;
using System.Net.Mail;

namespace BackEyes.Forms
{
    public partial class EmailForm : Form
    {
        public Mail? Mail { get; }

        public EmailForm(Mail? mail = null)
        {
            Mail = mail ?? new();
            InitializeComponent();
            WireUpFields(mail);
        }

        private void BtnAddMail_Click(object sender, EventArgs e)
        {
            var inputText = Interaction.InputBox("Provide an e-mail address in valid format:", "Add mail", string.Empty);

            if (!string.IsNullOrEmpty(inputText))
            {
                if (MailAddress.TryCreate(inputText, out MailAddress? _) && !cmbReceivers.Items.Contains(inputText))
                {
                    cmbReceivers.Items.Add(inputText);
                    cmbReceivers.SelectedIndex = 0;
                }
            }
        }

        private void BtnRemoveMail_Click(object sender, EventArgs e)
        {
            if (cmbReceivers.SelectedItem != null)
            {
                cmbReceivers.Items.Remove(cmbReceivers.SelectedItem);

                if (cmbReceivers.Items.Count > 0)
                {
                    cmbReceivers.SelectedIndex = 0;
                }
                else
                {
                    cmbReceivers.SelectedIndex = -1;
                    cmbReceivers.Text = string.Empty; 
                }
            }
        }

        private void BtnAttachmentAdd_Click(object sender, EventArgs e)
        {
            using var fileDialog = new OpenFileDialog();
            fileDialog.Filter = "Textual files|*.txt;*.log|Image files|*.jpg;*.jpeg;*.jpe;*.jfif;*.png;*.bmp;*.dib;*.gif;*.tif;*.tiff;*.ico;*.webp";

            if (fileDialog.ShowDialog() == DialogResult.OK)
            {
                txtAttachment.Text = fileDialog.FileName;
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            Mail!.Sender = txtSender.Text;
            Mail.Hostname = txtHostname.Text;
            Mail.AuthCode = txtAuthCode.Text;
            Mail.Port = int.TryParse(txtPort.Text, out int port) ? port : 0;
            Mail.Subject = txtSubject.Text;
            Mail.AttachmentPath = txtAttachment.Text;
            Mail.Body = txtBody.Text;

            Mail.Receivers.Clear();

            foreach (var item in cmbReceivers.Items.Cast<string>())
            {
                Mail.Receivers.Add(item);
            }

            if (!Mail.HasValidInput())
            {
                MessageBox.Show("Please check your form fields again.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                DialogResult = DialogResult.OK;
            }
        }

        private void WireUpFields(Mail? mail)
        {
            if (mail != null)
            {
                txtSender.Text = mail.Sender;
                txtHostname.Text = mail.Hostname;
                txtAuthCode.Text = mail.AuthCode;
                txtPort.Text = mail.Port.ToString();
                cmbReceivers.Items.AddRange(Mail!.Receivers.ToArray());
                cmbReceivers.SelectedItem = Mail.Receivers.FirstOrDefault();
                txtSubject.Text = mail.Subject;
                txtAttachment.Text = mail.AttachmentPath;
                txtBody.Text = mail.Body;
            }
        }
    }
}