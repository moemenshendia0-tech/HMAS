using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace HospitalSystem.DAL
{
    /// <summary>
    /// Data Access Layer – all SQL Server communication goes through here.
    /// Change the connection string below to match your server.
    /// </summary>
    public class DatabaseHelper
    {
        // ── Change server name / credentials as needed ──────────────────
      public static string ConnectionString =
    @"Server=localhost;Database=HospitalDB;Integrated Security=True;TrustServerCertificate=True;Encrypt=False;";
        // ────────────────────────────────────────────────────────────────

        /// <summary>Opens and returns a new, open SqlConnection.</summary>
        public static SqlConnection GetConnection()
        {
            SqlConnection con = new SqlConnection(ConnectionString);
            con.Open();
            return con;
        }

        // ════════════════════════════════════════════════════════════════
        //  AUTH
        // ════════════════════════════════════════════════════════════════

        /// <summary>
        /// Returns 0=success, 1=email not found, 2=wrong password, -1=error.
        /// Fills <paramref name="userID"/> and <paramref name="userType"/>.
        /// </summary>
        public static int Login(string email, string password,
                                ref int userID, ref int userType)
        {
            using (SqlConnection con = GetConnection())
            using (SqlCommand cmd = new SqlCommand("sp_Login", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Email",    email);
                cmd.Parameters.AddWithValue("@Password", password);
                cmd.Parameters.Add("@Status",   SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@UserID",   SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@UserType", SqlDbType.Int).Direction = ParameterDirection.Output;
                try
                {
                    cmd.ExecuteNonQuery();
                    userID   = (int)cmd.Parameters["@UserID"].Value;
                    userType = (int)cmd.Parameters["@UserType"].Value;
                    return   (int)cmd.Parameters["@Status"].Value;
                }
                catch { return -1; }
            }
        }

        /// <summary>
        /// Registers a new patient.
        /// Returns 1=success, 0=duplicate email, -1=error.
        /// </summary>
        public static int PatientSignup(string fullName, string email,
            string password, string phone, string address,
            DateTime birthDate, char gender, ref int newID)
        {
            using (SqlConnection con = GetConnection())
            using (SqlCommand cmd = new SqlCommand("sp_PatientSignup", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@FullName",  fullName);
                cmd.Parameters.AddWithValue("@Email",     email);
                cmd.Parameters.AddWithValue("@Password",  password);
                cmd.Parameters.AddWithValue("@Phone",     phone);
                cmd.Parameters.AddWithValue("@Address",   address);
                cmd.Parameters.AddWithValue("@BirthDate", birthDate);
                cmd.Parameters.AddWithValue("@Gender",    gender);
                cmd.Parameters.Add("@Status", SqlDbType.Int).Direction = ParameterDirection.Output;
                cmd.Parameters.Add("@NewID",  SqlDbType.Int).Direction = ParameterDirection.Output;
                try
                {
                    cmd.ExecuteNonQuery();
                    int status = (int)cmd.Parameters["@Status"].Value;
                    if (status == 1) newID = (int)cmd.Parameters["@NewID"].Value;
                    return status;
                }
                catch { return -1; }
            }
        }

        // ════════════════════════════════════════════════════════════════
        //  ADMIN
        // ════════════════════════════════════════════════════════════════

        public static bool AddDoctor(string fullName, string email,
            string password, DateTime birthDate, char gender,
            int deptID, string phone, string address,
            float charges, float salary,
            string qualification, string specialization, int workExp)
        {
            using (SqlConnection con = GetConnection())
            using (SqlCommand cmd = new SqlCommand("sp_AddDoctor", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@FullName",       fullName);
                cmd.Parameters.AddWithValue("@Email",          email);
                cmd.Parameters.AddWithValue("@Password",       password);
                cmd.Parameters.AddWithValue("@BirthDate",      birthDate);
                cmd.Parameters.AddWithValue("@Gender",         gender);
                cmd.Parameters.AddWithValue("@DeptID",         deptID);
                cmd.Parameters.AddWithValue("@Phone",          phone);
                cmd.Parameters.AddWithValue("@Address",        address);
                cmd.Parameters.AddWithValue("@Charges",        charges);
                cmd.Parameters.AddWithValue("@Salary",         salary);
                cmd.Parameters.AddWithValue("@Qualification",  qualification);
                cmd.Parameters.AddWithValue("@Specialization", specialization);
                cmd.Parameters.AddWithValue("@WorkExp",        workExp);
                try { cmd.ExecuteNonQuery(); return true; }
                catch (SqlException ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }

        public static bool RemoveDoctor(int doctorID)
        {
            return ExecuteNonQuery("sp_RemoveDoctor", new SqlParameter("@DoctorID", doctorID));
        }

        public static bool AddStaff(string fullName, string phone,
            string address, string designation, char gender,
            DateTime birthDate, string qualification, float salary)
        {
            using (SqlConnection con = GetConnection())
            using (SqlCommand cmd = new SqlCommand("sp_AddStaff", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@FullName",      fullName);
                cmd.Parameters.AddWithValue("@Phone",         phone);
                cmd.Parameters.AddWithValue("@Address",       address);
                cmd.Parameters.AddWithValue("@Designation",   designation);
                cmd.Parameters.AddWithValue("@Gender",        gender);
                cmd.Parameters.AddWithValue("@BirthDate",     birthDate);
                cmd.Parameters.AddWithValue("@Qualification", qualification);
                cmd.Parameters.AddWithValue("@Salary",        salary);
                try { cmd.ExecuteNonQuery(); return true; }
                catch { return false; }
            }
        }

        public static bool RemoveStaff(int staffID)
        {
            return ExecuteNonQuery("sp_RemoveStaff", new SqlParameter("@StaffID", staffID));
        }

        public static bool AddDepartment(string name, string description)
        {
            return ExecuteNonQuery("sp_AddDepartment",
                new SqlParameter("@DeptName",    name),
                new SqlParameter("@Description", description));
        }

        public static DataTable GetDepartmentSummary()
        {
            return FillTable("SELECT * FROM vw_DepartmentSummary");
        }

        public static DataTable GetPatientList()
        {
            return FillTable("SELECT * FROM vw_PatientList");
        }

        public static DataTable GetStaffList()
        {
            return FillTable("SELECT * FROM vw_StaffList");
        }

        public static DataRow GetDoctorProfile(int doctorID)
        {
            return ExecuteScalarRow("sp_GetDoctorProfile",
                new SqlParameter("@DoctorID", doctorID));
        }

        public static DataRow GetStaffProfile(int staffID)
        {
            return ExecuteScalarRow("sp_GetStaffProfile",
                new SqlParameter("@StaffID", staffID));
        }

        public static int GetTotalPatients()
        {
            DataTable dt = FillTable("SELECT * FROM vw_TotalPatients");
            return dt.Rows.Count > 0 ? Convert.ToInt32(dt.Rows[0][0]) : 0;
        }

        public static int GetTotalDoctors()
        {
            DataTable dt = FillTable("SELECT * FROM vw_TotalActiveDoctors");
            return dt.Rows.Count > 0 ? Convert.ToInt32(dt.Rows[0][0]) : 0;
        }

        public static decimal GetMonthlyIncome()
        {
            DataTable dt = FillTable("SELECT * FROM vw_MonthlyIncome");
            return dt.Rows.Count > 0 ? Convert.ToDecimal(dt.Rows[0][0]) : 0;
        }

        public static DataTable GetDepartments()
        {
            return FillTable("SELECT DeptID, DeptName FROM Department");
        }

        // ════════════════════════════════════════════════════════════════
        //  DOCTOR
        // ════════════════════════════════════════════════════════════════

        public static DataTable GetPendingAppointments(int doctorID)
        {
            return FillTableSP("sp_GetPendingAppointments",
                new SqlParameter("@DoctorID", doctorID));
        }

        public static DataTable GetTodaysAppointments(int doctorID)
        {
            return FillTableSP("sp_GetTodaysAppointments",
                new SqlParameter("@DoctorID", doctorID));
        }

        public static bool ApproveAppointment(int appointID)
        {
            return ExecuteNonQuery("sp_ApproveAppointment",
                new SqlParameter("@AppointID", appointID));
        }

        public static bool RejectAppointment(int appointID)
        {
            return ExecuteNonQuery("sp_RejectAppointment",
                new SqlParameter("@AppointID", appointID));
        }

        public static bool CompleteAppointment(int appointID, int doctorID,
            string disease, string progress, string prescription, bool paid)
        {
            using (SqlConnection con = GetConnection())
            using (SqlCommand cmd = new SqlCommand("sp_CompleteAppointment", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AppointID",    appointID);
                cmd.Parameters.AddWithValue("@DoctorID",     doctorID);
                cmd.Parameters.AddWithValue("@Disease",      disease);
                cmd.Parameters.AddWithValue("@Progress",     progress);
                cmd.Parameters.AddWithValue("@Prescription", prescription);
                cmd.Parameters.AddWithValue("@BillPaid",     paid ? 1 : 0);
                try { cmd.ExecuteNonQuery(); return true; }
                catch { return false; }
            }
        }

        public static DataTable GetPatientHistory(int doctorID)
        {
            return FillTableSP("sp_GetPatientHistory",
                new SqlParameter("@DoctorID", doctorID));
        }

        // ════════════════════════════════════════════════════════════════
        //  PATIENT
        // ════════════════════════════════════════════════════════════════

        public static DataRow GetPatientProfile(int patientID)
        {
            return ExecuteScalarRow("sp_GetPatientProfile",
                new SqlParameter("@PatientID", patientID));
        }

        public static DataTable GetDeptDoctors(string deptName)
        {
            return FillTableSP("sp_GetDeptDoctors",
                new SqlParameter("@DeptName", deptName));
        }

        public static DataTable GetFreeSlots(int doctorID, ref int count)
        {
            using (SqlConnection con = GetConnection())
            using (SqlCommand cmd = new SqlCommand("sp_GetFreeSlots", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DoctorID", doctorID);
                cmd.Parameters.Add("@SlotCount", SqlDbType.Int).Direction = ParameterDirection.Output;
                DataTable dt = new DataTable();
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    da.Fill(dt);
                count = (int)cmd.Parameters["@SlotCount"].Value;
                return dt;
            }
        }

        public static bool BookAppointment(int patientID, int doctorID, int slotHour)
        {
            using (SqlConnection con = GetConnection())
            using (SqlCommand cmd = new SqlCommand("sp_BookAppointment", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PatientID", patientID);
                cmd.Parameters.AddWithValue("@DoctorID",  doctorID);
                cmd.Parameters.AddWithValue("@SlotHour",  slotHour);
                try { cmd.ExecuteNonQuery(); return true; }
                catch (SqlException ex)
                {
                    MessageBox.Show(ex.Message, "Appointment Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }
        }

        public static DataTable GetCurrentAppointment(int patientID)
        {
            return FillTableSP("sp_GetCurrentAppointment",
                new SqlParameter("@PatientID", patientID));
        }

        public static DataTable GetTreatmentHistory(int patientID)
        {
            return FillTableSP("sp_GetTreatmentHistory",
                new SqlParameter("@PatientID", patientID));
        }

        public static DataTable GetBillHistory(int patientID)
        {
            return FillTableSP("sp_GetBillHistory",
                new SqlParameter("@PatientID", patientID));
        }

        public static DataTable GetPatientNotifications(int patientID)
        {
            return FillTableSP("sp_GetPatientNotifications",
                new SqlParameter("@PatientID", patientID));
        }

        // ════════════════════════════════════════════════════════════════
        //  HELPERS
        // ════════════════════════════════════════════════════════════════

        private static DataTable FillTable(string sql)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = GetConnection())
            using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
                da.Fill(dt);
            return dt;
        }

        private static DataTable FillTableSP(string proc, params SqlParameter[] parms)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = GetConnection())
            using (SqlCommand cmd = new SqlCommand(proc, con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                foreach (var p in parms) cmd.Parameters.Add(p);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    da.Fill(dt);
            }
            return dt;
        }

        private static DataRow ExecuteScalarRow(string proc, params SqlParameter[] parms)
        {
            DataTable dt = FillTableSP(proc, parms);
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        private static bool ExecuteNonQuery(string proc, params SqlParameter[] parms)
        {
            using (SqlConnection con = GetConnection())
            using (SqlCommand cmd = new SqlCommand(proc, con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                foreach (var p in parms) cmd.Parameters.Add(p);
                try { cmd.ExecuteNonQuery(); return true; }
                catch (SqlException ex)
                {
                    MessageBox.Show(ex.Message, "DB Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }
    }
}
