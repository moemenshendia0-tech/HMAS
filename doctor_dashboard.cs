using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using HospitalSystem.DAL;

namespace HospitalSystem.Forms
{
    public class DoctorDashboard : Form
    {
        private TabControl tabs;
        private Label      lblWelcome;

        // Pending appointments
        private DataGridView dgvPending;
        private Button       btnApprove, btnReject, btnRefreshPending;

        // Today's appointments
        private DataGridView dgvToday;
        private Button       btnComplete, btnRefreshToday;

        // Patient history
        private DataGridView dgvHistory;
        private Button       btnRefreshHistory;

        public DoctorDashboard()
        {
            InitializeUI();
            LoadAll();
        }

        private void InitializeUI()
        {
            this.Text          = "Doctor Dashboard – Hospital System";
            this.Size          = new Size(960, 640);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor     = Color.WhiteSmoke;
            this.Font          = new Font("Segoe UI", 9.5f);

            // Top bar
            Panel topBar = new Panel
            { Dock = DockStyle.Top, Height = 65, BackColor = Color.FromArgb(0, 100, 180) };

            lblWelcome = new Label
            {
                Text     = $"🩺  Doctor Dashboard  |  ID: {Session.UserID}",
                ForeColor = Color.White,
                Font     = new Font("Segoe UI", 13f, FontStyle.Bold),
                Location = new Point(20, 15),
                AutoSize = true
            };

            Button btnLogout = new Button
            {
                Text = "Logout", Location = new Point(840, 16),
                Size = new Size(90, 32), BackColor = Color.FromArgb(200, 50, 50),
                ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += (s, e) => { Session.Clear(); this.Close(); };

            topBar.Controls.AddRange(new Control[] { lblWelcome, btnLogout });

            // Tabs
            tabs = new TabControl
            {
                Location = new Point(10, 75),
                Size     = new Size(930, 520),
                Font     = new Font("Segoe UI", 9.5f)
            };

            tabs.TabPages.Add(BuildPendingTab());
            tabs.TabPages.Add(BuildTodayTab());
            tabs.TabPages.Add(BuildHistoryTab());

            this.Controls.Add(topBar);
            this.Controls.Add(tabs);
        }

        // ════════════════════════════════════════════════════════════════
        //  TABS
        // ════════════════════════════════════════════════════════════════

        private TabPage BuildPendingTab()
        {
            TabPage tab = new TabPage("📋 Pending Requests");
            tab.BackColor = Color.White;

            Label lbl = new Label
            {
                Text = "Appointment requests waiting for your approval today:",
                Location = new Point(10, 12), AutoSize = true, ForeColor = Color.DimGray
            };

            Panel btnP = new Panel { Location = new Point(10, 35), Size = new Size(900, 42) };
            btnApprove       = SmallBtn("✔ Approve",  0,  5, Color.FromArgb(0, 153, 102));
            btnReject        = SmallBtn("✘ Reject",  145, 5, Color.FromArgb(200, 50, 50));
            btnRefreshPending= SmallBtn("↻ Refresh",  290, 5, Color.Gray);

            btnApprove.Click       += BtnApprove_Click;
            btnReject.Click        += BtnReject_Click;
            btnRefreshPending.Click += (s, e) => LoadPending();

            btnP.Controls.AddRange(new Control[] { btnApprove, btnReject, btnRefreshPending });

            dgvPending = MakeGrid(85, 380);

            tab.Controls.Add(lbl);
            tab.Controls.Add(btnP);
            tab.Controls.Add(dgvPending);
            return tab;
        }

        private TabPage BuildTodayTab()
        {
            TabPage tab = new TabPage("📅 Today's Appointments");
            tab.BackColor = Color.White;

            Label lbl = new Label
            {
                Text = "Approved appointments for today:",
                Location = new Point(10, 12), AutoSize = true, ForeColor = Color.DimGray
            };

            Panel btnP = new Panel { Location = new Point(10, 35), Size = new Size(900, 42) };
            btnComplete    = SmallBtn("✔ Mark Complete", 0,   5, Color.FromArgb(0, 120, 215));
            btnRefreshToday= SmallBtn("↻ Refresh",        155, 5, Color.Gray);

            btnComplete.Click     += BtnComplete_Click;
            btnRefreshToday.Click += (s, e) => LoadToday();

            btnP.Controls.AddRange(new Control[] { btnComplete, btnRefreshToday });

            dgvToday = MakeGrid(85, 380);

            tab.Controls.Add(lbl);
            tab.Controls.Add(btnP);
            tab.Controls.Add(dgvToday);
            return tab;
        }

        private TabPage BuildHistoryTab()
        {
            TabPage tab = new TabPage("📜 Patient History");
            tab.BackColor = Color.White;

            btnRefreshHistory = SmallBtn("↻ Refresh", 10, 12, Color.Gray);
            btnRefreshHistory.Click += (s, e) => LoadHistory();

            dgvHistory = MakeGrid(55, 410);

            tab.Controls.Add(btnRefreshHistory);
            tab.Controls.Add(dgvHistory);
            return tab;
        }

        // ════════════════════════════════════════════════════════════════
        //  LOADERS
        // ════════════════════════════════════════════════════════════════

        private void LoadAll()
        {
            LoadPending();
            LoadToday();
            LoadHistory();
        }

        private void LoadPending()
        {
            dgvPending.DataSource = DatabaseHelper.GetPendingAppointments(Session.UserID);
        }

        private void LoadToday()
        {
            dgvToday.DataSource = DatabaseHelper.GetTodaysAppointments(Session.UserID);
        }

        private void LoadHistory()
        {
            dgvHistory.DataSource = DatabaseHelper.GetPatientHistory(Session.UserID);
        }

        // ════════════════════════════════════════════════════════════════
        //  EVENTS
        // ════════════════════════════════════════════════════════════════

        private void BtnApprove_Click(object sender, EventArgs e)
        {
            int id = GetSelectedID(dgvPending, "AppointID"); if (id < 0) return;
            if (DatabaseHelper.ApproveAppointment(id))
            {
                MessageBox.Show("Appointment approved.", "Done",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadPending(); LoadToday();
            }
        }

        private void BtnReject_Click(object sender, EventArgs e)
        {
            int id = GetSelectedID(dgvPending, "AppointID"); if (id < 0) return;
            if (MessageBox.Show("Reject this appointment?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                if (DatabaseHelper.RejectAppointment(id)) LoadPending();
            }
        }

        private void BtnComplete_Click(object sender, EventArgs e)
        {
            int id = GetSelectedID(dgvToday, "AppointID"); if (id < 0) return;
            using (CompleteAppointmentForm f = new CompleteAppointmentForm(id, Session.UserID))
            {
                if (f.ShowDialog() == DialogResult.OK) LoadToday();
            }
        }

        // ════════════════════════════════════════════════════════════════
        //  HELPERS
        // ════════════════════════════════════════════════════════════════

        private int GetSelectedID(DataGridView dgv, string colName)
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row first.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return -1;
            }
            return Convert.ToInt32(dgv.SelectedRows[0].Cells[colName].Value);
        }

        private DataGridView MakeGrid(int top, int height)
        {
            return new DataGridView
            {
                Location            = new Point(10, top),
                Size                = new Size(905, height),
                ReadOnly            = true,
                SelectionMode       = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect         = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor     = Color.White,
                BorderStyle         = BorderStyle.None,
                RowHeadersVisible   = false,
                AllowUserToAddRows  = false
            };
        }

        private Button SmallBtn(string text, int x, int y, Color color)
        {
            Button b = new Button
            {
                Text = text, Location = new Point(x, y), Size = new Size(135, 30),
                BackColor = color, ForeColor = Color.White, FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand, Font = new Font("Segoe UI", 8.5f)
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }
    }

    // ════════════════════════════════════════════════════════════════
    //  Complete Appointment Dialog
    // ════════════════════════════════════════════════════════════════
    public class CompleteAppointmentForm : Form
    {
        private int _appointID, _doctorID;
        private TextBox   txtDisease, txtProgress, txtPrescription;
        private CheckBox  chkPaid;
        private Button    btnSave, btnCancel;

        public CompleteAppointmentForm(int appointID, int doctorID)
        {
            _appointID = appointID;
            _doctorID  = doctorID;
            Build();
        }

        private void Build()
        {
            this.Text            = "Complete Appointment";
            this.Size            = new Size(450, 340);
            this.StartPosition   = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.BackColor       = Color.White;
            this.Font            = new Font("Segoe UI", 9.5f);

            int y = 20;
            AddRow("Diagnosed Disease",  ref y, out txtDisease);
            AddRow("Progress / Notes",   ref y, out txtProgress);
            AddRow("Prescription",       ref y, out txtPrescription);

            chkPaid = new CheckBox
            { Text = "Bill Paid", Location = new Point(30, y), AutoSize = true };
            y += 35;

            btnSave = new Button
            {
                Text = "Save & Complete", Location = new Point(30, y),
                Size = new Size(180, 36), BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White, FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.OK, Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button
            {
                Text = "Cancel", Location = new Point(225, y),
                Size = new Size(180, 36), BackColor = Color.Gray,
                ForeColor = Color.White, FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.Cancel, Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;

            this.Controls.AddRange(new Control[]
            { txtDisease, txtProgress, txtPrescription, chkPaid, btnSave, btnCancel });
            this.AcceptButton = btnSave;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!DatabaseHelper.CompleteAppointment(
                _appointID, _doctorID,
                txtDisease.Text.Trim(),
                txtProgress.Text.Trim(),
                txtPrescription.Text.Trim(),
                chkPaid.Checked))
            {
                MessageBox.Show("Could not save. Try again.", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.DialogResult = DialogResult.None;
            }
        }

        private void AddRow(string label, ref int y, out TextBox txt)
        {
            Label l = new Label { Text = label, Location = new Point(30, y), AutoSize = true };
            txt = new TextBox
            {
                Location    = new Point(30, y + 20),
                Size        = new Size(375, 26),
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.AddRange(new Control[] { l, txt });
            y += 55;
        }
    }
}
