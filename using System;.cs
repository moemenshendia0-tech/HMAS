using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using HospitalSystem.DAL;

namespace HospitalSystem.Forms
{
    public class AdminDashboard : Form
    {
        private TabControl tabs;
        private Label lblWelcome;

        // Stats labels
        private Label lblPatients, lblDoctors, lblIncome;

        // Departments tab
        private DataGridView dgvDepts;
        private TextBox      txtDeptName, txtDeptDesc;
        private Button       btnAddDept, btnRefreshDepts;

        // Doctors tab
        private DataGridView dgvDoctors;
        private Button       btnAddDoctor, btnRemoveDoctor, btnDoctorProfile;

        // Staff tab
        private DataGridView dgvStaff;
        private Button       btnAddStaff, btnRemoveStaff;

        // Patients tab
        private DataGridView dgvPatients;
        private Button       btnRefreshPatients;

        public AdminDashboard()
        {
            InitializeUI();
            LoadDashboard();
        }

        private void InitializeUI()
        {
            this.Text            = "Admin Dashboard – Hospital System";
            this.Size            = new Size(960, 680);
            this.StartPosition   = FormStartPosition.CenterScreen;
            this.BackColor       = Color.WhiteSmoke;
            this.Font            = new Font("Segoe UI", 9.5f);

            // ── Top bar ─────────────────────────────────────────────────
            Panel topBar = new Panel
            { Dock = DockStyle.Top, Height = 70, BackColor = Color.FromArgb(0, 120, 215) };

            lblWelcome = new Label
            {
                Text      = "👤  Admin Panel",
                ForeColor = Color.White,
                Font      = new Font("Segoe UI", 14f, FontStyle.Bold),
                Location  = new Point(20, 15),
                AutoSize  = true
            };

            Button btnLogout = new Button
            {
                Text      = "Logout",
                Location  = new Point(840, 18),
                Size      = new Size(90, 34),
                BackColor = Color.FromArgb(200, 50, 50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor    = Cursors.Hand,
                Font      = new Font("Segoe UI", 9f, FontStyle.Bold)
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += (s, e) => { Session.Clear(); this.Close(); };

            topBar.Controls.Add(lblWelcome);
            topBar.Controls.Add(btnLogout);

            // ── Stats panel ──────────────────────────────────────────────
            Panel statsPanel = new Panel
            { Location = new Point(10, 80), Size = new Size(930, 70) };

            lblPatients = MakeStat(statsPanel, "👥 Patients\n–", 0, Color.FromArgb(0, 153, 102));
            lblDoctors  = MakeStat(statsPanel, "🩺 Doctors\n–",  310, Color.FromArgb(0, 120, 215));
            lblIncome   = MakeStat(statsPanel, "💰 Monthly Income\n–", 620, Color.FromArgb(200, 120, 0));

            // ── Tabs ────────────────────────────────────────────────────
            tabs = new TabControl
            {
                Location = new Point(10, 160),
                Size     = new Size(930, 460),
                Font     = new Font("Segoe UI", 9.5f)
            };

            tabs.TabPages.Add(BuildOverviewTab());
            tabs.TabPages.Add(BuildDoctorsTab());
            tabs.TabPages.Add(BuildStaffTab());
            tabs.TabPages.Add(BuildPatientsTab());

            this.Controls.Add(topBar);
            this.Controls.Add(statsPanel);
            this.Controls.Add(tabs);
        }

        // ════════════════════════════════════════════════════════════════
        //  TAB BUILDERS
        // ════════════════════════════════════════════════════════════════

        private TabPage BuildOverviewTab()
        {
            TabPage tab = new TabPage("🏥 Departments");
            tab.BackColor = Color.White;

            // Input panel
            Panel inp = new Panel { Location = new Point(10, 10), Size = new Size(895, 80),
                                    BorderStyle = BorderStyle.FixedSingle };

            Label l1 = new Label { Text = "Dept Name:", Location = new Point(10, 15), AutoSize = true };
            txtDeptName = new TextBox { Location = new Point(100, 12), Size = new Size(180, 26),
                                        BorderStyle = BorderStyle.FixedSingle };
            Label l2 = new Label { Text = "Description:", Location = new Point(300, 15), AutoSize = true };
            txtDeptDesc = new TextBox { Location = new Point(385, 12), Size = new Size(300, 26),
                                        BorderStyle = BorderStyle.FixedSingle };

            btnAddDept = MakeSmallButton("Add Department", 695, 12, Color.FromArgb(0, 153, 102));
            btnAddDept.Click += BtnAddDept_Click;

            btnRefreshDepts = MakeSmallButton("Refresh", 820, 12, Color.Gray);
            btnRefreshDepts.Click += (s, e) => LoadDepartments();

            inp.Controls.AddRange(new Control[] { l1, txtDeptName, l2, txtDeptDesc,
                                                   btnAddDept, btnRefreshDepts });

            dgvDepts = MakeGrid(100, 320);

            tab.Controls.Add(inp);
            tab.Controls.Add(dgvDepts);
            return tab;
        }

        private TabPage BuildDoctorsTab()
        {
            TabPage tab = new TabPage("🩺 Doctors");
            tab.BackColor = Color.White;

            Panel btnPanel = new Panel { Location = new Point(10, 10), Size = new Size(895, 45) };
            btnAddDoctor    = MakeSmallButton("➕ Add Doctor",    0,   8, Color.FromArgb(0, 120, 215));
            btnRemoveDoctor = MakeSmallButton("🗑 Remove Doctor", 150, 8, Color.FromArgb(200, 50, 50));
            btnDoctorProfile= MakeSmallButton("👤 View Profile",  300, 8, Color.DimGray);

            btnAddDoctor.Click     += (s, e) => { new AddDoctorForm().ShowDialog(); LoadDoctors(); };
            btnRemoveDoctor.Click  += BtnRemoveDoctor_Click;
            btnDoctorProfile.Click += BtnDoctorProfile_Click;

            btnPanel.Controls.AddRange(new Control[] { btnAddDoctor, btnRemoveDoctor, btnDoctorProfile });

            dgvDoctors = MakeGrid(60, 360);

            tab.Controls.Add(btnPanel);
            tab.Controls.Add(dgvDoctors);
            return tab;
        }

        private TabPage BuildStaffTab()
        {
            TabPage tab = new TabPage("👥 Staff");
            tab.BackColor = Color.White;

            Panel btnPanel = new Panel { Location = new Point(10, 10), Size = new Size(895, 45) };
            btnAddStaff    = MakeSmallButton("➕ Add Staff",    0,  8, Color.FromArgb(0, 153, 102));
            btnRemoveStaff = MakeSmallButton("🗑 Remove Staff", 150, 8, Color.FromArgb(200, 50, 50));

            btnAddStaff.Click    += (s, e) => { new AddStaffForm().ShowDialog(); LoadStaff(); };
            btnRemoveStaff.Click += BtnRemoveStaff_Click;

            btnPanel.Controls.AddRange(new Control[] { btnAddStaff, btnRemoveStaff });

            dgvStaff = MakeGrid(60, 360);

            tab.Controls.Add(btnPanel);
            tab.Controls.Add(dgvStaff);
            return tab;
        }

        private TabPage BuildPatientsTab()
        {
            TabPage tab = new TabPage("🧑‍⚕️ Patients");
            tab.BackColor = Color.White;

            btnRefreshPatients = MakeSmallButton("Refresh", 10, 12, Color.Gray);
            btnRefreshPatients.Click += (s, e) => LoadPatients();

            dgvPatients = MakeGrid(55, 365);

            tab.Controls.Add(btnRefreshPatients);
            tab.Controls.Add(dgvPatients);
            return tab;
        }

        // ════════════════════════════════════════════════════════════════
        //  DATA LOADERS
        // ════════════════════════════════════════════════════════════════

        private void LoadDashboard()
        {
            try
            {
                lblPatients.Text = $"👥 Patients\n{DatabaseHelper.GetTotalPatients()}";
                lblDoctors.Text  = $"🩺 Doctors\n{DatabaseHelper.GetTotalDoctors()}";
                lblIncome.Text   = $"💰 Monthly Income\n{DatabaseHelper.GetMonthlyIncome():C0}";
                LoadDepartments();
                LoadDoctors();
                LoadStaff();
                LoadPatients();
            }
            catch (Exception ex)
            {
                MessageBox.Show("DB Error: " + ex.Message);
            }
        }

        private void LoadDepartments()
        {
            dgvDepts.DataSource = DatabaseHelper.GetDepartmentSummary();
        }

        private void LoadDoctors()
        {
            dgvDoctors.DataSource = DatabaseHelper.FillDoctorGrid();
        }

        private void LoadStaff()
        {
            dgvStaff.DataSource = DatabaseHelper.GetStaffList();
        }

        private void LoadPatients()
        {
            dgvPatients.DataSource = DatabaseHelper.GetPatientList();
        }

        // ════════════════════════════════════════════════════════════════
        //  EVENT HANDLERS
        // ════════════════════════════════════════════════════════════════

        private void BtnAddDept_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDeptName.Text)) return;
            if (DatabaseHelper.AddDepartment(txtDeptName.Text.Trim(), txtDeptDesc.Text.Trim()))
            {
                txtDeptName.Clear(); txtDeptDesc.Clear();
                LoadDepartments();
                MessageBox.Show("Department added.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnRemoveDoctor_Click(object sender, EventArgs e)
        {
            if (dgvDoctors.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(dgvDoctors.SelectedRows[0].Cells["DoctorID"].Value);
            if (MessageBox.Show("Remove this doctor?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                if (DatabaseHelper.RemoveDoctor(id)) LoadDoctors();
            }
        }

        private void BtnDoctorProfile_Click(object sender, EventArgs e)
        {
            if (dgvDoctors.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(dgvDoctors.SelectedRows[0].Cells["DoctorID"].Value);
            new DoctorProfileForm(id).ShowDialog();
        }

        private void BtnRemoveStaff_Click(object sender, EventArgs e)
        {
            if (dgvStaff.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(dgvStaff.SelectedRows[0].Cells["ID"].Value);
            if (MessageBox.Show("Remove this staff member?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                if (DatabaseHelper.RemoveStaff(id)) LoadStaff();
            }
        }

        // ════════════════════════════════════════════════════════════════
        //  UI HELPERS
        // ════════════════════════════════════════════════════════════════

        private Label MakeStat(Panel parent, string text, int x, Color color)
        {
            Panel card = new Panel
            {
                Location  = new Point(x, 5),
                Size      = new Size(290, 60),
                BackColor = color,
                BorderStyle = BorderStyle.None
            };
            Label l = new Label
            {
                Text      = text,
                ForeColor = Color.White,
                Font      = new Font("Segoe UI", 11f, FontStyle.Bold),
                Dock      = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            card.Controls.Add(l);
            parent.Controls.Add(card);
            return l;
        }

        private DataGridView MakeGrid(int top, int height)
        {
            return new DataGridView
            {
                Location          = new Point(10, top),
                Size              = new Size(895, height),
                ReadOnly          = true,
                SelectionMode     = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect       = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor   = Color.White,
                BorderStyle       = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false
            };
        }

        private Button MakeSmallButton(string text, int x, int y, Color color)
        {
            Button b = new Button
            {
                Text      = text,
                Location  = new Point(x, y),
                Size      = new Size(135, 30),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor    = Cursors.Hand,
                Font      = new Font("Segoe UI", 8.5f)
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }
    }
}
