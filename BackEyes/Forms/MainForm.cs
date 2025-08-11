using BackEyes.Models;
using BackEyes.Services;
using System.ComponentModel;

namespace BackEyes.Forms
{
    public partial class MainForm : Form
    {
        private readonly BindingList<Alert> alerts = new();
        private Alert? selectedAlert;

        private readonly MonitoringService monitoringService;

        public MainForm(MonitoringService monitoringService)
        {
            this.monitoringService = monitoringService;
            monitoringService.WorkingEvent += OnEventInvoke;
            InitializeComponent();

            listBoxAlerts.DataSource = alerts;
        }

        private void Form_Resize(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Minimized)
            {
                if (!btnStart.Enabled)
                {
                    Hide();
                    ShowInTaskbar = false;
                }
                else
                {
                    ShowInTaskbar = true;
                }
            }
        }

        private void NotifyIcon_Click(object sender, MouseEventArgs e)
        {
            Show();
            WindowState = FormWindowState.Normal;
            ShowInTaskbar = true;
        }

        private void ListBoxAlerts_SelectedValueChanged(object sender, EventArgs e)
        {
            selectedAlert = listBoxAlerts.SelectedItem as Alert;
        }

        private void BtnStart_Click(object sender, EventArgs e)
        {
            if (selectedAlert == null)
            {
                MessageBox.Show("You haven't selected alert!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (selectedAlert.HasExpired)
            {
                MessageBox.Show("Selected alert time has expired!","Warning",MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SetControlState(false);
            monitoringService.Start(selectedAlert!);
        }

        private void BtnStop_Click(object sender, EventArgs e)
        {
            monitoringService.Stop(selectedAlert!);
        }

        private void BtnCreate_Click(object sender, EventArgs e)
        {
            var form = new AlertForm();

            if (form.ShowDialog() == DialogResult.OK)
            {
                alerts.Add(form.Alert!);
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (selectedAlert == null)
            {
                MessageBox.Show("You haven't selected alert!","Warning",MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var form = new AlertForm(selectedAlert!);

            if (form.ShowDialog() == DialogResult.OK)
            {
                selectedAlert!.Title = form.Alert!.Title;
                selectedAlert.StartTime = form.Alert.StartTime;
                selectedAlert!.EndTime = form.Alert.EndTime;
                selectedAlert.Interval = form.Alert.Interval;
                selectedAlert.LogFile = form.Alert.LogFile;
                selectedAlert.Mail = form.Alert.Mail;
                selectedAlert.Address = form.Alert.Address;

                RefreshList();
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (selectedAlert != null)
            {
                alerts.Remove(selectedAlert);
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            if (!alerts.Any())
            {
                return;
            }

            var dialogResult = MessageBox.Show("You are about to remove all alarms. Do you wish to proceed?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (dialogResult == DialogResult.Yes)
            {
                alerts.Clear();
            }
        }

        private void SetControlState(bool state)
        {
            btnStop.Enabled = !state;
            btnStart.Enabled = state;
            btnCreate.Enabled = state;
            btnEdit.Enabled = state;
            btnDelete.Enabled = state;
            btnClear.Enabled = state;
            listBoxAlerts.Enabled = state;
        }

        private void OnEventInvoke()
        {
            if (InvokeRequired)
            {
                var action = new Action(() => { monitoringService.Stop(selectedAlert!); });
                Invoke(action);
            }

            SetControlState(true);
        }

        private void RefreshList()
        {
            listBoxAlerts.DataSource = null;
            listBoxAlerts.DataSource = alerts;
        }
    }
}