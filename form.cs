using System;
using System.Drawing;
using System.Windows.Forms;
using HospitalSystem.DAL;

namespace HospitalSystem.Forms
{
    public class SignupForm : Form
    {
        private TextBox txtName, txtEmail, txtPass, txtPhone, txtAddress;
        private DateTimePicker dtpBirth;
        private RadioButton    rbMale, rbFemale;
        private Button         btnRegister, btnCancel;
        private Label          lblError;

        public SignupForm()
        {
            InitializeUI();
        }

        private void InitializeUI()
        {
            this.Text            = "Patient Registration";
            this.Size            = new Size(480, 580);
            this.StartPosition   = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.BackColor       = Color.White;
            this.Font            = new Font("Segoe UI", 9.5f);

            // Header
            Panel header = new Panel
            { Dock = DockStyle.Top, Height = 60, BackColor = Color.FromArgb(0, 153, 102) };
            Label lbl = new Label
            {
                Text = "New Patient Registration",
                Dock = DockStyle.Fill,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };
            header.Controls.Add(lbl);

            int y = 80;
            AddRow("Full Name",     ref y, out txtName);
            AddRow("Email",         ref y, out txtEmail);
            AddRow("Password",      ref y, out txtPass, isPass: true);
            AddRow("Phone Number",  ref y, out txtPhone);
            AddRow("Address",       ref y, out txtAddress);

            Label lblBirth = new Label
            { Text = "Date of Birth", Location = new Point(30, y), AutoSize = true };
            dtpBirth = new DateTimePicker
            {
                Location = new Point(160, y - 2),
                Size     = new Size(280, 28),
                Format   = DateTimePickerFormat.Short,
                MaxDate  = DateTime.Today.AddYears(-5)
            };
            y += 40;

            Label lblGender = new Label
            { Text = "Gender", Location = new Point(30, y), AutoSize = true };
            rbMale   = new RadioButton { Text = "Male",   Location = new Point(160, y), Checked = true };
            rbFemale = new RadioButton { Text = "Female", Location = new Point(230, y) };
            y += 40;

            lblError = new Label
            {
                Text = "", ForeColor = Color.Red,
                Location = new Point(30, y), Size = new Size(400, 22),
                TextAlign = ContentAlignment.MiddleCenter
            };
            y += 28;

            btnRegister = new Button
            {
                Text = "Register", Location = new Point(30, y),
                Size = new Size(190, 38), BackColor = Color.FromArgb(0, 153, 102),
                ForeColor = Color.White, FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold), Cursor = Cursors.Hand
            };
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.Click += BtnRegister_Click;

            btnCancel = new Button
            {
                Text = "Cancel", Location = new Point(240, y),
                Size = new Size(190, 38), BackColor = Color.Gray,
                ForeColor = Color.White, FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10f), Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[] {
                header, lblBirth, dtpBirth, lblGender, rbMale, rbFemale,
                lblError, btnRegister, btnCancel
            });
            this.AcceptButton = btnRegister;
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            lblError.Text = "";

            if (string.IsNullOrWhiteSpace(txtName.Text)  ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtPass.Text))
            {
                lblError.Text = "Name, Email and Password are required.";
                return;
            }

            if (txtPass.Text.Length < 6)
            {
                lblError.Text = "Password must be at least 6 characters.";
                return;
            }

            int newID = 0;
            char gender = rbMale.Checked ? 'M' : 'F';

            int result = DatabaseHelper.PatientSignup(
                txtName.Text.Trim(), txtEmail.Text.Trim(),
                txtPass.Text.Trim(), txtPhone.Text.Trim(),
                txtAddress.Text.Trim(), dtpBirth.Value, gender, ref newID);

            switch (result)
            {
                case 1:
                    MessageBox.Show("Registration successful! You can now log in.",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                    break;
                case 0:
                    lblError.Text = "This email is already registered.";
                    break;
                default:
                    lblError.Text = "An error occurred. Please try again.";
                    break;
            }
        }

        private void AddRow(string labelText, ref int y, out TextBox txt, bool isPass = false)
        {
            Label l = new Label
            { Text = labelText, Location = new Point(30, y), AutoSize = true };
            txt = new TextBox
            {
                Location     = new Point(160, y - 2),
                Size         = new Size(280, 28),
                Font         = new Font("Segoe UI", 10f),
                PasswordChar = isPass ? '●' : '\0',
                BorderStyle  = BorderStyle.FixedSingle
            };
            this.Controls.Add(l);
            this.Controls.Add(txt);
            y += 40;
        }
    }
}
