using System;
using System.Drawing;
using System.Windows.Forms;
using HospitalSystem.DAL;

namespace HospitalSystem.Forms
{
    public class LoginForm : Form
    {
        // ── Controls ────────────────────────────────────────────────────
        private Label      lblTitle, lblEmail, lblPass, lblError;
        private TextBox    txtEmail, txtPass;
        private Button     btnLogin, btnSignup;
        private CheckBox   chkShow;
        private PictureBox picLogo;

        public LoginForm()
        {
            InitializeUI();
        }

        private void InitializeUI()
        {
            // Form
            this.Text            = "Hospital Appointment System – Login";
            this.Size            = new Size(460, 540);
            this.StartPosition   = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox     = false;
            this.BackColor       = Color.White;
            this.Font            = new Font("Segoe UI", 9.5f);

            // Header panel
            Panel header = new Panel
            {
                Dock      = DockStyle.Top,
                Height    = 100,
                BackColor = Color.FromArgb(0, 120, 215)
            };

            lblTitle = new Label
            {
                Text      = "🏥  Hospital Appointment System",
                ForeColor = Color.White,
                Font      = new Font("Segoe UI", 14f, FontStyle.Bold),
                AutoSize  = false,
                Size      = new Size(440, 60),
                Location  = new Point(10, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };
            header.Controls.Add(lblTitle);

            // Email
            lblEmail = MakeLabel("Email Address", 130);
            txtEmail = MakeTextBox(170, false);

            // Password
            lblPass = MakeLabel("Password", 225);
            txtPass = MakeTextBox(265, true);

            chkShow = new CheckBox
            {
                Text     = "Show password",
                Location = new Point(40, 305),
                AutoSize = true,
                ForeColor = Color.Gray
            };
            chkShow.CheckedChanged += (s, e) =>
                txtPass.PasswordChar = chkShow.Checked ? '\0' : '●';

            // Error label
            lblError = new Label
            {
                Text      = "",
                ForeColor = Color.Red,
                Location  = new Point(40, 330),
                Size      = new Size(370, 22),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Buttons
            btnLogin = MakeButton("Login", 370, Color.FromArgb(0, 120, 215));
            btnLogin.Click += BtnLogin_Click;

            btnSignup = MakeButton("New Patient? Sign Up", 420, Color.Gray);
            btnSignup.Click += (s, e) =>
            {
                new SignupForm().ShowDialog();
            };

            // Assemble
            this.Controls.Add(header);
            this.Controls.Add(lblEmail);
            this.Controls.Add(txtEmail);
            this.Controls.Add(lblPass);
            this.Controls.Add(txtPass);
            this.Controls.Add(chkShow);
            this.Controls.Add(lblError);
            this.Controls.Add(btnLogin);
            this.Controls.Add(btnSignup);

            // Enter key submits
            this.AcceptButton = btnLogin;
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            lblError.Text = "";

            if (string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtPass.Text))
            {
                lblError.Text = "Please fill in all fields.";
                return;
            }

            int userID = 0, userType = 0;
            int result = DatabaseHelper.Login(
                txtEmail.Text.Trim(), txtPass.Text.Trim(),
                ref userID, ref userType);

            switch (result)
            {
                case 0:
                    Session.UserID   = userID;
                    Session.UserType = userType;
                    OpenDashboard(userType);
                    break;
                case 1:
                    lblError.Text = "Email not found.";
                    break;
                case 2:
                    lblError.Text = "Incorrect password.";
                    break;
                default:
                    lblError.Text = "Connection error. Check DB settings.";
                    break;
            }
        }

        private void OpenDashboard(int userType)
        {
            Form dash;
            switch (userType)
            {
                case 1: dash = new PatientDashboard();  break;
                case 2: dash = new DoctorDashboard();   break;
                case 3: dash = new AdminDashboard();    break;
                default: return;
            }
            this.Hide();
            dash.FormClosed += (s, e) => { this.Show(); ClearFields(); };
            dash.Show();
        }

        private void ClearFields()
        {
            txtEmail.Text = txtPass.Text = "";
            lblError.Text = "";
            Session.Clear();
        }

        // ── UI helpers ──────────────────────────────────────────────────
        private Label MakeLabel(string text, int top)
        {
            return new Label
            {
                Text      = text,
                Location  = new Point(40, top),
                AutoSize  = true,
                ForeColor = Color.DimGray,
                Font      = new Font("Segoe UI", 9f)
            };
        }

        private TextBox MakeTextBox(int top, bool isPass)
        {
            return new TextBox
            {
                Location       = new Point(40, top),
                Size           = new Size(370, 30),
                Font           = new Font("Segoe UI", 10f),
                PasswordChar   = isPass ? '●' : '\0',
                BorderStyle    = BorderStyle.FixedSingle
            };
        }

        private Button MakeButton(string text, int top, Color color)
        {
            Button b = new Button
            {
                Text      = text,
                Location  = new Point(40, top),
                Size      = new Size(370, 38),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 10f, FontStyle.Bold),
                Cursor    = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }
    }
}
