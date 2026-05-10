using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using HospitalSystem.DAL;

namespace HospitalSystem.Forms
{
    // ════════════════════════════════════════════════════════════════
    //  Add Doctor Form
    // ════════════════════════════════════════════════════════════════
    public class AddDoctorForm : Form
    {
        private TextBox  txtName, txtEmail, txtPass, txtPhone, txtAddress,
                         txtQual, txtSpec, txtCharges, txtSalary, txtExp;
        private ComboBox cboDept;
        private RadioButton rbM, rbF;
        private DateTimePicker dtpBirth;
        private Button   btnSave, btnCancel;
        private Label    lblError;

        public AddDoctorForm()
        {
            Build();
            LoadDepts();
        }

        private void Build()
        {
            this.Text = "Register New Doctor";
            this.Size = new Size(520, 660);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 9.5f);

            Panel hdr = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = Color.FromArgb(0, 100, 180) };
            Label hl  = new Label { Text = "Doctor Registration", Dock = DockStyle.Fill,
                                     ForeColor = Color.White, Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                                     TextAlign = ContentAlignment.MiddleCenter };
            hdr.Controls.Add(hl);

            int y = 70;
            AddField("Full Name",       ref y, out txtName);
            AddField("Email",           ref y, out txtEmail);
            AddField("Password",        ref y, out txtPass, isPass: true);
            AddField("Phone",           ref y, out txtPhone);
            AddField("Address",         ref y, out txtAddress);
            AddField("Qualification",   ref y, out txtQual);
            AddField("Specialization",  ref y, out txtSpec);
            AddField("Charges/Visit",   ref y, out txtCharges);
            AddField("Monthly Salary",  ref y, out txtSalary);
            AddField("Work Exp (yrs)",  ref y, out txtExp);

            // Dept
            Label ld = new Label { Text = "Department", Location = new Point(25, y), AutoSize = true };
            cboDept = new ComboBox
            {
                Location = new Point(165, y - 2), Size = new Size(300, 26),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            y += 38;

            // Birthdate
            Label lb = new Label { Text = "Birth Date", Location = new Point(25, y), AutoSize = true };
            dtpBirth = new DateTimePicker
            {
                Location = new Point(165, y - 2), Size = new Size(300, 26),
                Format = DateTimePickerFormat.Short,
                MaxDate = DateTime.Today.AddYears(-25)
            };
            y += 38;

            // Gender
            Label lg = new Label { Text = "Gender", Location = new Point(25, y), AutoSize = true };
            rbM = new RadioButton { Text = "Male",   Location = new Point(165, y), Checked = true };
            rbF = new RadioButton { Text = "Female", Location = new Point(240, y) };
            y += 38;

            lblError = new Label
            { Text = "", ForeColor = Color.Red, Location = new Point(25, y),
              Size = new Size(450, 20), TextAlign = ContentAlignment.MiddleCenter };
            y += 26;

            btnSave = MakeBtn("Save", 25, y, Color.FromArgb(0, 100, 180));
            btnSave.Click += BtnSave_Click;
            btnCancel = MakeBtn("Cancel", 245, y, Color.Gray);
            btnCancel.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[] {
                hdr, ld, cboDept, lb, dtpBirth, lg, rbM, rbF,
                lblError, btnSave, btnCancel
            });
            this.AcceptButton = btnSave;
        }

        private void LoadDepts()
        {
            DataTable dt = DatabaseHelper.GetDepartments();
            cboDept.DataSource    = dt;
            cboDept.DisplayMember = "DeptName";
            cboDept.ValueMember   = "DeptID";
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            lblError.Text = "";
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtPass.Text) ||
                cboDept.SelectedItem == null)
            {
                lblError.Text = "Name, Email, Password and Department are required.";
                return;
            }

            if (!float.TryParse(txtCharges.Text, out float charges) ||
                !float.TryParse(txtSalary.Text,  out float salary)  ||
                !int.TryParse(txtExp.Text,         out int exp))
            {
                lblError.Text = "Charges, Salary and Experience must be numbers.";
                return;
            }

            int deptID = Convert.ToInt32(cboDept.SelectedValue);
            char gender = rbM.Checked ? 'M' : 'F';

            bool ok = DatabaseHelper.AddDoctor(
                txtName.Text.Trim(), txtEmail.Text.Trim(), txtPass.Text.Trim(),
                dtpBirth.Value, gender, deptID,
                txtPhone.Text.Trim(), txtAddress.Text.Trim(),
                charges, salary,
                txtQual.Text.Trim(), txtSpec.Text.Trim(), exp);

            if (ok)
            {
                MessageBox.Show("Doctor registered successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
        }

        private void AddField(string label, ref int y, out TextBox txt, bool isPass = false)
        {
            Label l = new Label { Text = label, Location = new Point(25, y), AutoSize = true };
            txt = new TextBox
            {
                Location = new Point(165, y - 2), Size = new Size(300, 26),
                PasswordChar = isPass ? '●' : '\0', BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(l);
            this.Controls.Add(txt);
            y += 38;
        }

        private Button MakeBtn(string t, int x, int y, Color c)
        {
            Button b = new Button
            {
                Text = t, Location = new Point(x, y), Size = new Size(200, 34),
                BackColor = c, ForeColor = Color.White, FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }
    }

    // ════════════════════════════════════════════════════════════════
    //  Add Staff Form
    // ════════════════════════════════════════════════════════════════
    public class AddStaffForm : Form
    {
        private TextBox txtName, txtPhone, txtAddress, txtDesg, txtQual, txtSalary;
        private RadioButton rbM, rbF;
        private DateTimePicker dtpBirth;
        private Button btnSave, btnCancel;
        private Label  lblError;

        public AddStaffForm()
        {
            Build();
        }

        private void Build()
        {
            this.Text = "Add Staff Member";
            this.Size = new Size(480, 480);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 9.5f);

            Panel hdr = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = Color.FromArgb(0, 153, 102) };
            Label hl  = new Label { Text = "Add Staff Member", Dock = DockStyle.Fill,
                                     ForeColor = Color.White, Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                                     TextAlign = ContentAlignment.MiddleCenter };
            hdr.Controls.Add(hl);

            int y = 70;
            AddField("Full Name",    ref y, out txtName);
            AddField("Phone",        ref y, out txtPhone);
            AddField("Address",      ref y, out txtAddress);
            AddField("Designation",  ref y, out txtDesg);
            AddField("Qualification",ref y, out txtQual);
            AddField("Salary",       ref y, out txtSalary);

            Label lb = new Label { Text = "Birth Date", Location = new Point(25, y), AutoSize = true };
            dtpBirth = new DateTimePicker
            {
                Location = new Point(165, y - 2), Size = new Size(270, 26),
                Format = DateTimePickerFormat.Short
            };
            y += 38;

            Label lg = new Label { Text = "Gender", Location = new Point(25, y), AutoSize = true };
            rbM = new RadioButton { Text = "Male",   Location = new Point(165, y), Checked = true };
            rbF = new RadioButton { Text = "Female", Location = new Point(240, y) };
            y += 38;

            lblError = new Label
            { Text = "", ForeColor = Color.Red, Location = new Point(25, y), Size = new Size(420, 20) };
            y += 26;

            btnSave   = MakeBtn("Save",   25,  y, Color.FromArgb(0, 153, 102));
            btnCancel = MakeBtn("Cancel", 225, y, Color.Gray);
            btnSave.Click   += BtnSave_Click;
            btnCancel.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[] {
                hdr, lb, dtpBirth, lg, rbM, rbF, lblError, btnSave, btnCancel
            });
            this.AcceptButton = btnSave;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            lblError.Text = "";
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtDesg.Text))
            {
                lblError.Text = "Name and Designation are required.";
                return;
            }
            if (!float.TryParse(txtSalary.Text, out float salary))
            {
                lblError.Text = "Salary must be a number.";
                return;
            }
            char gender = rbM.Checked ? 'M' : 'F';
            bool ok = DatabaseHelper.AddStaff(
                txtName.Text.Trim(), txtPhone.Text.Trim(), txtAddress.Text.Trim(),
                txtDesg.Text.Trim(), gender, dtpBirth.Value,
                txtQual.Text.Trim(), salary);
            if (ok) { MessageBox.Show("Staff member added.", "Success"); this.Close(); }
        }

        private void AddField(string label, ref int y, out TextBox txt)
        {
            Label l = new Label { Text = label, Location = new Point(25, y), AutoSize = true };
            txt = new TextBox
            {
                Location = new Point(165, y - 2), Size = new Size(270, 26),
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(l); this.Controls.Add(txt);
            y += 38;
        }

        private Button MakeBtn(string t, int x, int y, Color c)
        {
            Button b = new Button
            {
                Text = t, Location = new Point(x, y), Size = new Size(185, 34),
                BackColor = c, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }
    }

    // ════════════════════════════════════════════════════════════════
    //  Doctor Profile View
    // ════════════════════════════════════════════════════════════════
    public class DoctorProfileForm : Form
    {
        public DoctorProfileForm(int doctorID)
        {
            this.Text = "Doctor Profile";
            this.Size = new Size(420, 420);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 9.5f);

            DataRow r = DatabaseHelper.GetDoctorProfile(doctorID);
            if (r == null) { this.Controls.Add(new Label { Text = "Profile not found.", Location = new Point(20, 20) }); return; }

            Panel hdr = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = Color.FromArgb(0, 100, 180) };
            Label hl  = new Label
            {
                Text = r["FullName"].ToString(), Dock = DockStyle.Fill,
                ForeColor = Color.White, Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };
            hdr.Controls.Add(hl);

            int y = 70;
            void Row(string label, string val)
            {
                this.Controls.Add(new Label { Text = label + ":", Location = new Point(20, y),
                    Font = new Font("Segoe UI", 9f, FontStyle.Bold), AutoSize = true, ForeColor = Color.DimGray });
                this.Controls.Add(new Label { Text = val, Location = new Point(180, y), AutoSize = true });
                y += 32;
            }

            Row("Department",     r["DeptName"].ToString());
            Row("Specialization", r["Specialization"].ToString());
            Row("Qualification",  r["Qualification"].ToString());
            Row("Age",            r["Age"] + " years");
            Row("Gender",         r["Gender"].ToString() == "M" ? "Male" : "Female");
            Row("Phone",          r["Phone"].ToString());
            Row("Charges/Visit",  $"{r["ChargesPerVisit"]:C0}");
            Row("Patients Treated", r["PatientsTreated"].ToString());
            Row("Reputation Index",  $"{Convert.ToDouble(r["ReputeIndex"]):F2}");
            Row("Work Experience", r["WorkExperience"] + " years");

            Button btnClose = new Button
            {
                Text = "Close", Location = new Point(20, y), Size = new Size(360, 34),
                BackColor = Color.DimGray, ForeColor = Color.White, FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => this.Close();

            this.Controls.Add(hdr);
            this.Controls.Add(btnClose);
        }
    }
}
