🎓 OgrenciNotGoruntuleme (Student Grade Viewer)
A Windows Forms application developed with C# to allow students to view their exam grades and course averages by entering their student ID.

📌 About the Project
OgrenciNotGoruntuleme is a desktop application designed for students to query and inspect their academic records. Users log in using their student ID, and the application queries a SQL Server database to fetch detailed grade reports, including exam scores, project marks, course averages, and pass/fail statuses.

The project was developed to practice C# Windows Forms UI integration with SQL Server, handling data tables, table joins (INNER JOIN), and working with UI components like DevExpress GridControl.

✨ Features
Student Login System: Access grade details securely by inputting a unique student ID number.

Detailed Grade Querying: Retrieves and displays Exam 1, Exam 2, Exam 3, Project scores, overall average, and final pass/fail status (Durum).

Relational Data Presentation: Joins student grades with course details to display relevant academic records accurately.

Enhanced UI Controls: Uses DevExpress GridControl (gridControl1) to present grade lists cleanly.

Dynamic Window Context: Sets the main view title dynamically to reflect the logged-in student's ID.

🛠️ Technologies Used
Language: C#

Framework: .NET Framework (Windows Forms)

Database: Microsoft SQL Server

Data Access: ADO.NET (SqlCommand, SqlDataAdapter, DataTable)

UI Components: DevExpress WinForms (GridControl)

🗄️ Database
The application connects to a SQL Server database using a custom helper class (SqlBaglantisi).

The grade retrieval logic relies on an INNER JOIN query between two main tables:

tbl_Notlar (Stores student IDs, course IDs, exam scores, project scores, average, and status)

tbl_Dersler (Stores course IDs and course names)

Expected Schema / Fields:

OgrenciId

DersId

Sinav1, Sinav2, Sinav3

Proje

Ortalama

Durum

Note: Ensure your local SQL Server instance is running and update the connection string inside the SqlBaglantisi class before executing the project.

🚀 Getting Started
Clone or download this repository.

Open the .sln solution file in Visual Studio.

Ensure DevExpress WinForms tools/packages are installed and referenced properly.

Update the SQL connection string inside SqlBaglantisi.cs to match your local database instance.

Create and populate the database with tbl_Notlar and tbl_Dersler tables.

Build and run the project (F5).

🎯 Learning Objectives
This project helped practice:

Constructing multi-form navigation in C# Windows Forms.

Passing data parameters across forms (numara parameter transfer).

Executing SQL queries with parameterization (@p1) to ensure data safety.

Joining relational database tables using INNER JOIN.

Binding complex controls (GridControl) with database outputs via DataTable.

🔮 Future Improvements
Add authentication and password verification for student logins.

Create an Admin/Teacher portal to allow adding, editing, and deleting grades.

Add dynamic calculation for passing/failing status and grade letter evaluation.

Move hardcoded connection strings into App.config or an encrypted settings file.

Improve error handling and display user-friendly messages for invalid student IDs.

Developer: ugursema
