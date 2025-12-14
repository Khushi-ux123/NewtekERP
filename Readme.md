📦 NewtekERP – ERP Frontend Assignment (C#.NET WinForms)
👩‍💻 Candidate

Name: Khushi Sharma
Assignment: ERP Frontend UI – Newtek Electricals
Technology: C#.NET (WinForms)

🎯 Objective

To build a clean and functional ERP-style frontend interface using C#.NET WinForms, based on the provided Testing Screen reference.
This application demonstrates UI development, CRUD operations, data handling, validation, auto-calculation, and Excel export.

🛠 Technology Stack

Language: C#

Framework: .NET 6.0 (Windows)

UI: Windows Forms (WinForms)

Data Storage: In-memory collections (List<T>)

Export: CSV (Excel compatible)

IDE: Visual Studio / VS Code

📂 Project Structure

(No separate folders were created; all files are placed directly in the project root as per development approach.)

Key files:

Program.cs – Application entry point

TestingScreenForm.cs – Main Testing Screen UI

Models.cs – Data models (PartCode, Party, IEC, TestingScreenData, etc.)

DataAccess.cs – In-memory repositories

NewtekERP.csproj – Project configuration

README.md – Documentation

🧩 Implemented Modules
1️⃣ Master Modules (CRUD – In-Memory)

The following masters are implemented using Add / Edit / Delete / List logic:

Part Code Master

Party Master

IEC Standard Master

Model Master

Class Master

VA Master

Label Master

Each master includes:

Auto Created DateTime

Auto Username

Proper field validation

In-memory storage (List)

2️⃣ Testing Screen (Main Form)
🔹 Input Fields

Points

Set

Quantity (auto-calculated)

BD %

Pri. Vol %

Excitation %

Ratio Error %

Phase Error (MIN)

Class

🔹 Buttons

New – Clears all input fields

Save – Saves record and updates grid

Print – Print preview of report

Export to Excel – Exports grid data to CSV

3️⃣ Data Grid

The Testing Screen grid includes:

Column Name
Sr.No
BD %
Pri.Vol %
Excitation %
Ratio Error %
Phase Error (MIN)
Class
Status

Grid updates instantly after saving records.

4️⃣ Auto Calculation (Mandatory Requirement)

Formula:

Quantity = Points × Set


Invalid or empty inputs are treated as 0

Quantity updates instantly on input change

📤 Excel Export

Grid data is exported to CSV

CSV file opens directly in Microsoft Excel

Includes headers and all grid rows

🖨 Print Feature

Print Preview implemented using PrintDocument

Demonstrates reporting functionality

Suitable for production extension

🧠 Data Handling Logic

All data stored in in-memory repositories

Clean separation between:

UI

Models

Data Access

No external database dependency