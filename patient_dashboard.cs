using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using HospitalSystem.DAL;

namespace HospitalSystem.Forms
{
    public class PatientDashboard : Form
    {
        private TabControl tabs;
        private Label      lblWelcome, lblCurrentAppt;

        // Book Appointment
        private ComboBox   cboDept, cboDoctor, cboSlot;
        private Button     btnLoadDoctors, btnLoadSlots, btnBook;
        private DataGridView dgvDoctorInfo;

        // Appointment status
        private Label      lblApptStatus;
        private Button     btnCheckNotif;

        // Treatment history
        private DataGridView dgvTreatment;

        // Bill history
        private DataGridView dgvBills;

        public PatientDashboard()
        {
            InitializeUI();
            LoadProfile();
            LoadCurrentAppointment();
            LoadDepartments();
        }

        private void InitializeUI()
        {
            this.Text          = "Patient Dashboard – Hospital System";
            this.Size          = new Size(940, 640);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor     = Color.WhiteSmoke;
            this.Font          = new Font("Segoe UI", 9.5f);

            // Top bar
            Panel topBar = new Panel
            { Dock = DockStyle.Top, Height = 65, BackColor = Color.FromArgb(0, 153, 102) };

            lblWelcome = new Label
            {
                Text = "🧑‍⚕️  Patient Dashboard",
                ForeColor = Color.White, Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                Location = new Point(20, 15), AutoSize = true
            };

            Button btnLogout = new Button
            {
                Text = "Logout", Location = new Point(820, 16), Size = new Size(90, 32),
                BackColor = Color.FromArgb(200, 50, 50), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += (s, e) => { Session.Clear(); this.Close(); };

            topBar.Controls.AddRange(new Control[] { lblWelcome, btnLogout });

            // Current appointment status bar
            Panel apptBar = new Panel
            { Location = new Point(10, 75), Size = new Size(905, 45),
              BackColor = Color.FromArgb(230, 245, 255), BorderStyle = BorderStyle.FixedSingle };

            lblApptStatus = new Label
            {
                Text = "Loading appointment status…",
                Location = new Point(10, 12), AutoSize = true
            };

            btnCheckNotif = new Button
            {
                Text = "🔔 Notifications", Location = new Point(760, 8), Size = new Size(130, 28),
                BackColor = Color.FromArgb(0, 120, 215), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
            };
            btnCheckNotif.FlatAppearance.BorderSize = 0;
            btnCheckNotif.Click += BtnCheckNotif_Click;

            apptBar.Controls.AddRange(new Control[] { lblApptStatus, btnCheckNotif });

            // Tabs
            tabs = new TabControl
            {
                Location = new Point(10, 130),
                Size     = new Size(910, 460),
                Font     = new Font("Segoe UI", 9.5f)
            };

            tabs.TabPages.Add(BuildBookTab());
            tabs.TabPages.Add(BuildTreatmentTab());
            tabs.TabPages.Add(BuildBillsTab());

            this.Controls.Add(topBar);
            this.Controls.Add(apptBar);
            this.Controls.Add(tabs);
        }

        // ════════════════════════════════════════════════════════════════
        //  TABS
        // ════════════════════════════════════════════════════════════════

        private TabPage BuildBookTab()
        {
            TabPage tab = new TabPage("📅 Book Appointment");
            tab.BackColor = Color.White;

            // Step 1 – choose department
            Label l1 = new Label { Text = "1. Select Department:", Location = new Point(15, 15), AutoSize = true };
            cboDept = new ComboBox
            {
                Location = new Point(170, 12), Size = new Size(220, 28),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cboDept.SelectedIndexChanged += (s, e) => btnLoadDoctors.Enabled = cboDept.SelectedIndex >= 0;

            btnLoadDoctors = new Button
            {
                Text = "Show Doctors →", Location = new Point(405, 10), Size = new Size(130, 28),
                BackColor = Color.FromArgb(0, 120, 215), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand, Enabled = false
            };
            btnLoadDoctors.FlatAppearance.BorderSize = 0;
            btnLoadDoctors.Click += BtnLoadDoctors_Click;

            // Doctor grid
            dgvDoctorInfo = new DataGridView
            {
                Location = new Point(15, 48), Size = new Size(870, 140),
                ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                RowHeadersVisible = false, AllowUserToAddRows = false, MultiSelect = false
            };

            // Step 2 – choose doctor
            Label l2 = new Label { Text = "2. Select Doctor:", Location = new Point(15, 200), AutoSize = true };
            cboDoctor = new ComboBox
            {
                Location = new Point(170, 197), Size = new Size(220, 28),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            btnLoadSlots = new Button
            {
                Text = "Get Free Slots →", Location = new Point(405, 196), Size = new Size(130, 28),
                BackColor = Color.FromArgb(0, 153, 102), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
            };
            btnLoadSlots.FlatAppearance.BorderSize = 0;
            btnLoadSlots.Click += BtnLoadSlots_Click;

            // Step 3 – choose slot
            Label l3 = new Label { Text = "3. Select Time Slot:", Location = new Point(15, 240), AutoSize = true };
            cboSlot = new ComboBox
            {
                Location = new Point(170, 237), Size = new Size(220, 28),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            btnBook = new Button
            {
                Text = "✔ Book Appointment", Location = new Point(15, 280), Size = new Size(200, 38),
                BackColor = Color.FromArgb(0, 153, 102), ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnBook.FlatAppearance.BorderSize = 0;
            btnBook.Click += BtnBook_Click;

            tab.Controls.AddRange(new Control[] {
                l1, cboDept, btnLoadDoctors,
                dgvDoctorInfo,
                l2, cboDoctor, btnLoadSlots,
                l3, cboSlot,
                btnBook
            });
            return tab;
        }

        private TabPage BuildTreatmentTab()
        {
            TabPage tab = new TabPage("📋 Treatment History");
            tab.BackColor = Color.White;

            Button btnRefresh = new Button
            {
                Text = "↻ Refresh", Location = new Point(10, 10), Size = new Size(100, 28),
                BackColor = Color.Gray, ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
            };
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Click += (s, e) => LoadTreatmentHistory();

            dgvTreatment = MakeGrid(48, 390);
            tab.Controls.AddRange(new Control[] { btnRefresh, dgvTreatment });
            return tab;
        }

        private TabPage BuildBillsTab()
        {
            TabPage tab = new TabPage("💳 Bill History");
            tab.BackColor = Color.White;

            Button btnRefresh = new Button
            {
                Text = "↻ Refresh", Location = new Point(10, 10), Size = new Size(100, 28),
                BackColor = Color.Gray, ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
            };
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.Click += (s, e) => LoadBillHistory();

            dgvBills = MakeGrid(48, 390);
            tab.Controls.AddRange(new Control[] { btnRefresh, dgvBills });
            return tab;
        }

        // ════════════════════════════════════════════════════════════════
        //  LOADERS
        // ════════════════════════════════════════════════════════════════

        private void LoadProfile()
        {
            DataRow row = DatabaseHelper.GetPatientProfile(Session.UserID);
            if (row != null)
                lblWelcome.Text = $"🧑‍⚕️  Welcome, {row["FullName"]}";
        }

        private void LoadCurrentAppointment()
        {
            DataTable dt = DatabaseHelper.GetCurrentAppointment(Session.UserID);
            if (dt.Rows.Count == 0)
            {
                lblApptStatus.Text = "No active appointment.";
                return;
            }
            DataRow r = dt.Rows[0];
            string status = r["AppointmentStatus"].ToString() == "1" ? "✅ Approved" : "⏳ Pending";
            lblApptStatus.Text =
                $"Current Appointment:  Dr. {r["DoctorName"]}  |  {r["AppointDate"]}  |  Status: {status}";
        }

        private void LoadDepartments()
        {
            DataTable dt = DatabaseHelper.GetDepartments();
            cboDept.DataSource    = dt;
            cboDept.DisplayMember = "DeptName";
            cboDept.ValueMember   = "DeptID";
            cboDept.SelectedIndex = -1;
        }

        private void LoadTreatmentHistory()
        {
            dgvTreatment.DataSource = DatabaseHelper.GetTreatmentHistory(Session.UserID);
        }

        private void LoadBillHistory()
        {
            dgvBills.DataSource = DatabaseHelper.GetBillHistory(Session.UserID);
        }

        // ════════════════════════════════════════════════════════════════
        //  EVENTS
        // ════════════════════════════════════════════════════════════════

        private void BtnLoadDoctors_Click(object sender, EventArgs e)
        {
            if (cboDept.SelectedItem == null) return;
            string deptName = ((DataRowView)cboDept.SelectedItem)["DeptName"].ToString();
            DataTable dt = DatabaseHelper.GetDeptDoctors(deptName);
            dgvDoctorInfo.DataSource = dt;

            cboDoctor.DataSource    = dt.Copy();
            cboDoctor.DisplayMember = "DoctorName";
            cboDoctor.ValueMember   = "DoctorID";
            cboDoctor.SelectedIndex = -1;
        }

        private void BtnLoadSlots_Click(object sender, EventArgs e)
        {
            if (cboDoctor.SelectedItem == null) return;
            int docID = Convert.ToInt32(cboDoctor.SelectedValue);
            int count = 0;
            DataTable dt = DatabaseHelper.GetFreeSlots(docID, ref count);

            cboSlot.Items.Clear();
            foreach (DataRow r in dt.Rows)
                cboSlot.Items.Add(r["Free Slot"].ToString());

            if (count == 0)
                MessageBox.Show("No free slots available today for this doctor.",
                    "No Slots", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnBook_Click(object sender, EventArgs e)
        {
            if (cboDoctor.SelectedItem == null || cboSlot.SelectedItem == null)
            {
                MessageBox.Show("Please select a doctor and a time slot.", "Incomplete",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int docID = Convert.ToInt32(cboDoctor.SelectedValue);

            // Parse hour from slot text like "9:00 AM" or "2:00 PM"
            string slot = cboSlot.SelectedItem.ToString();
            int hour = ParseSlotHour(slot);

            if (DatabaseHelper.BookAppointment(Session.UserID, docID, hour))
            {
                MessageBox.Show("Appointment request sent! Waiting for doctor approval.",
                    "Booked", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadCurrentAppointment();
            }
        }

        private void BtnCheckNotif_Click(object sender, EventArgs e)
        {
            DataTable dt = DatabaseHelper.GetPatientNotifications(Session.UserID);
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("No new notifications.", "Notifications",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string msg = "";
            foreach (DataRow r in dt.Rows)
            {
                string statusText = r["AppointmentStatus"].ToString() switch
                {
                    "1" => "✅ APPROVED",
                    "3" => "✔ COMPLETED",
                    "4" => "❌ REJECTED",
                    _   => "Updated"
                };
                msg += $"• Dr. {r["DoctorName"]} – {r["AppointDate"]} → {statusText}\n";
            }
            MessageBox.Show(msg, "Notifications", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadCurrentAppointment();
            LoadTreatmentHistory();
        }

        private int ParseSlotHour(string slot)
        {
            // Format: "9:00 AM" / "12:00 PM" / "2:00 PM"
            bool pm = slot.Contains("PM");
            int hour = int.Parse(slot.Split(':')[0]);
            if (pm && hour != 12) hour += 12;
            if (!pm && hour == 12) hour = 0;
            return hour;
        }

        private DataGridView MakeGrid(int top, int height)
        {
            return new DataGridView
            {
                Location = new Point(10, top), Size = new Size(885, height),
                ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                RowHeadersVisible = false, AllowUserToAddRows = false
            };
        }
    }
}
