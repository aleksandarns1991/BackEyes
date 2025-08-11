using BackEyes.Models;
using Microsoft.VisualBasic;
using System.Text.RegularExpressions;

namespace BackEyes.Forms
{
    public partial class AlertForm : Form
    {
        public Alert? Alert { get; }

        public AlertForm(Alert? alert = null)
        {
            Alert = alert ?? new();
            InitializeComponent();
            WireUpFields(alert);
        }

        private void BtnBrowseFile(object sender, EventArgs e)
        {
            using var fileDialog = new SaveFileDialog();
            fileDialog.Filter = "Textual file|*.txt,*.log";

            if (fileDialog.ShowDialog() == DialogResult.OK)
            {
                txtLogFile.Text = fileDialog.FileName;
            }
        }

        private void BtnAddMail_Click(object sender, EventArgs e)
        {
            var form = new EmailForm();

            if (form.ShowDialog() == DialogResult.OK)
            {
                Alert!.Mail = form.Mail;
                lblMail.Text = "1 mail selected.";
            }
        }

        private void BtnMailEdit_Click(object sender, EventArgs e)
        {
            if (Alert?.Mail == null)
            {
                MessageBox.Show("No e-mail address selected!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var form = new EmailForm(Alert?.Mail);

            if (form.ShowDialog() == DialogResult.OK)
            {
                Alert!.Mail!.Sender = form.Mail!.Sender;
                Alert!.Mail.AuthCode = form.Mail!.AuthCode;
                Alert!.Mail.Hostname = form.Mail!.Hostname;
                Alert!.Mail.Port = form.Mail!.Port;
                Alert!.Mail.Receivers = form.Mail!.Receivers;
                Alert!.Mail.Subject = form.Mail!.Subject;
                Alert!.Mail.AttachmentPath = form.Mail!.AttachmentPath;
                Alert!.Mail.Body = form.Mail!.Body;
            }
        }

        private void BtnMailDelete_Click(object sender, EventArgs e)
        {
            Alert!.Mail = null;
            lblMail.Text = "No mail selected.";
        }

        private void BtnAddLink_Click(object sender, EventArgs e)
        {
            var inputText = Interaction.InputBox("Provide link in proper format.The list must belong to rentry.co:", "Add link", Alert?.Address!);

            if (!string.IsNullOrEmpty(inputText))
            {
                if (Regex.IsMatch(inputText, @"^https:\/\/rentry\.co\/[a-zA-Z0-9]+\/?$"))
                {
                    Alert!.Address = inputText;
                    lblLink.Text = "Link is selected.";
                }
            }
        }

        private void BtnRemoveLink_Click(object sender, EventArgs e)
        {
            Alert!.Address = "https://rentry.co";
            lblLink.Text = "No link selected.";
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            Alert!.Title = txtTitle.Text;
            Alert.StartTime = new TimeSpan(dateTimePickerStart.Value.Hour, dateTimePickerStart.Value.Minute, 0);
            Alert.EndTime = new TimeSpan(dateTimePickerEnd.Value.Hour, dateTimePickerEnd.Value.Minute, 0);
            Alert.Interval = (int)numericInterval.Value;
            Alert.Description = txtDescription.Text;
            Alert.LogFile = txtLogFile.Text;
            Alert.RunOnStart = chkStartup.Checked;

            if (!Alert.HasValidInput())
            {
                MessageBox.Show("Please provide right information.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                DialogResult = DialogResult.OK;
            }
        }

        private void WireUpFields(Alert? alert)
        {
            if (alert != null)
            {
                txtTitle.Text = alert.Title;
                dateTimePickerStart.Value = DateTime.Today.Add(alert.StartTime);
                dateTimePickerEnd.Value = DateTime.Today.Add(alert.EndTime);
                numericInterval.Value = (int)alert.Interval;
                txtDescription.Text = alert.Description;
                chkStartup.Checked = alert.RunOnStart;
                txtLogFile.Text = alert.LogFile;
                lblMail.Text = alert.Mail != null ? "1 mail selected." : "No mail selected.";
                lblLink.Text = !string.IsNullOrEmpty(alert.Address) ? "Link is selected" : "No link selected.";
            }
        }
    }
}