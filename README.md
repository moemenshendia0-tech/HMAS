# 🏥 Hospital Appointment Management System
### C# Windows Forms + SQL Server

---

## 📋 المحتويات (Project Structure)

```
HospitalSystem/
│
├── Program.cs                      ← Entry point
├── Session.cs                      ← Logged-in user session
│
├── DAL/
│   ├── DatabaseHelper.cs           ← ALL database calls (DAL layer)
│   └── DatabaseHelperExt.cs        ← Extra admin queries
│
├── Forms/
│   ├── LoginForm.cs                ← Login + redirect by role
│   ├── SignupForm.cs               ← Patient registration
│   ├── AdminDashboard.cs           ← Full admin panel
│   ├── DoctorDashboard.cs          ← Doctor panel + complete appointment dialog
│   ├── PatientDashboard.cs         ← Patient panel + booking flow
│   └── HelperForms.cs              ← AddDoctor / AddStaff / DoctorProfile forms
│
└── Database.sql                    ← Full SQL Server script (run this first!)
```

---

## ⚙️ Setup Steps

### 1. Run the Database Script

Open **SQL Server Management Studio (SSMS)** and run:

```
Database.sql
```

This creates `HospitalDB` with all tables, stored procedures, triggers, views, and seed data.

**Default admin account:**
- Email: `admin@hospital.com`
- Password: `admin123`

---

### 2. Set Connection String

Open `DAL/DatabaseHelper.cs` and update line 17:

```csharp
// For SQL Server Express (default install):
public static string ConnectionString =
    @"Server=.\SQLEXPRESS;Database=HospitalDB;Integrated Security=True;";

// For full SQL Server with Windows Auth:
// @"Server=YOUR_SERVER_NAME;Database=HospitalDB;Integrated Security=True;"

// For SQL auth (username/password):
// @"Server=YOUR_SERVER;Database=HospitalDB;User Id=sa;Password=yourpass;"
```

---

### 3. Create Visual Studio Project

1. Open **Visual Studio** → New Project → **Windows Forms App (.NET Framework)**
2. Name it `HospitalSystem`
3. Delete the auto-generated `Form1.cs`
4. Add all the `.cs` files from this folder to the project
5. Build and Run (`F5`)

---

## 🔐 User Roles

| Role    | Type | Capabilities |
|---------|------|-------------|
| Admin   | 3    | Manage doctors, staff, departments, view all patients |
| Doctor  | 2    | Approve/reject appointments, complete visits, view patient history |
| Patient | 1    | Book appointments, view treatment history, view bills |

---

## 🗄️ Database Objects

### Tables
- `LoginTable` – credentials for all users
- `Patient` – patient profiles
- `Doctor` – doctor profiles + stats
- `Department` – hospital departments
- `OtherStaff` – non-doctor staff
- `Appointment` – all appointments with full lifecycle tracking

### Stored Procedures (16)
`sp_Login`, `sp_PatientSignup`, `sp_AddDoctor`, `sp_RemoveDoctor`,
`sp_AddStaff`, `sp_RemoveStaff`, `sp_AddDepartment`, `sp_GetDoctorProfile`,
`sp_GetStaffProfile`, `sp_GetPendingAppointments`, `sp_GetTodaysAppointments`,
`sp_ApproveAppointment`, `sp_RejectAppointment`, `sp_CompleteAppointment`,
`sp_GetPatientHistory`, `sp_GetPatientProfile`, `sp_GetDeptDoctors`,
`sp_GetFreeSlots`, `sp_BookAppointment`, `sp_GetCurrentAppointment`,
`sp_GetTreatmentHistory`, `sp_GetBillHistory`, `sp_GetPatientNotifications`

### Triggers (7)
- `trg_OneActiveAppointment` – patient can't double-book
- `trg_SoftDeleteDoctor` – marks doctor inactive instead of deleting
- `trg_NormaliseStaff` – normalises text casing
- `trg_NoDrop_Table / Proc / View` – protects schema from accidental drops

### Views (7)
`vw_TotalPatients`, `vw_TotalActiveDoctors`, `vw_MonthlyIncome`,
`vw_DepartmentSummary`, `vw_PatientList`, `vw_StaffList`, `vw_MonthlyAppointments`

### Function
`fn_SplitString` – splits comma-separated time slots

---

## 🔄 Appointment Flow

```
Patient books → Status: PENDING (2)
      ↓
Doctor approves → Status: APPROVED (1)   OR   Doctor rejects → Status: REJECTED (4)
      ↓
Doctor completes visit → Status: COMPLETED (3)
   (fills Disease / Progress / Prescription / Bill)
```

---

## 💡 Architecture

- **3-Tier Architecture**: UI Forms → DAL (DatabaseHelper) → SQL Server
- **All DB logic in Stored Procedures** – no raw SQL in C# code
- **Session class** holds logged-in user data across all forms
- Role-based routing at login (Patient/Doctor/Admin → different dashboards)
