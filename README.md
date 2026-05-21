# Smart Attendance System

Desktop **C# WinForms (.NET 8)** semester project with **SQL Server**, **webcam**, and **LBPH face recognition** (OpenCvSharp).

## Features

| Feature | Description |
|---------|-------------|
| Teacher Login | Secure teacher authentication |
| Student Registration | Register roll no, name, department + capture face |
| Face Recognition | LBPH model trained from captured samples |
| Mark Attendance | Select subject → scan face → mark present |
| Select Subject | Subject management per teacher |
| Attendance Report | Filter by date/subject/roll + export CSV |

## Requirements

- Windows 10/11
- **Visual Studio 2022** (Desktop development with .NET)
- **.NET 8 SDK**
- **SQL Server Express** — `DESKTOP-PK6B2RD\SQLEXPRESS`
- **SQL Server Management Studio (SSMS)**
- Webcam

## Step 1: Create Database

1. Open **SSMS** and connect to: `DESKTOP-PK6B2RD\SQLEXPRESS`
2. Open file: `Database\SmartAttendanceDB.sql`
3. Click **Execute (F5)**

Default login: **admin** / **admin123**

## Step 2: Open & Run Project

1. Open `SmartAttendanceSystem.sln` in Visual Studio
2. Right-click solution → **Restore NuGet Packages**
3. Build: **Ctrl+Shift+B**
4. Run: **F5**

If SQL Server name is different, edit `Helpers\ConnectionSettings.cs`:

```csharp
public const string ConnectionString =
    "Data Source=YOUR_SERVER\\SQLEXPRESS;Initial Catalog=SmartAttendanceDB;Integrated Security=True;TrustServerCertificate=True;";
```

## How to Use

### 1. Teacher Login
- Username: `admin`
- Password: `admin123`

### 2. Register Student
1. **Student Registration** → fill Roll No, Name, etc.
2. Click **Save Student**
3. **Start Camera** → capture **15+** face samples (slightly move head)
4. Click **Train Face Model**

### 3. Mark Attendance
1. **Mark Attendance** → select subject
2. **Start Camera** → student looks at webcam
3. **Mark Attendance (Scan Face)**

### 4. Reports
- **Attendance Report** → filter dates → **Export CSV**

## Project Structure

```
SmartAttendanceSystem/
├── Database/              SQL script
├── SmartAttendanceSystem/
│   ├── DAL/               DatabaseHelper
│   ├── Models/            Entity classes
│   ├── Services/          FaceRecognitionService
│   ├── Forms/             All WinForms screens
│   ├── Helpers/           Connection, UI, Session
│   └── HaarCascade/       Face detection XML
```

## Troubleshooting

| Problem | Solution |
|---------|----------|
| Database connection failed | Run SQL script; check server name; enable SQL Server service |
| Webcam not found | Connect camera; close Zoom/Teams |
| Face not recognized | Capture more samples; re-train model; use good lighting |
| Haar cascade missing | Ensure `haarcascade_frontalface_default.xml` is in `HaarCascade` folder |

## Technology

- C# Windows Forms (.NET 8)
- Microsoft.Data.SqlClient
- OpenCvSharp4 (face detect + LBPH recognizer)
- SQL Server Express

---

**Semester Project** — Smart Attendance System with Face Recognition
