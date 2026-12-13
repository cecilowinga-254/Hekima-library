Attribute VB_Name = "SetupHekimaLibrary"
Option Compare Database
Option Explicit

' Run ONLY in a NEW, BLANK Access database named HekimaLibrary.accdb.
' Alt+F11 > Insert > Module. Paste this entire file ONCE.
' Ctrl+G > enter: BuildHekimaLibrary
' If your module already contains Option Compare Database, remove the extra line.
Public Sub BuildHekimaLibrary()
    On Error GoTo SetupError
    Dim db As DAO.Database
    Set db = CurrentDb
    If TableExists("Books") Then
        MsgBox "This database is already initialized. Do not run this setup again.", vbExclamation
        Exit Sub
    End If

    db.Execute "CREATE TABLE [Books] ([BookID] COUNTER CONSTRAINT [pk_Books] PRIMARY KEY, [BookCode] TEXT(30) NOT NULL, [Title] TEXT(160) NOT NULL, [Author] TEXT(120) NOT NULL, [Category] TEXT(80) NOT NULL, [ISBN] TEXT(30), [TotalCopies] LONG NOT NULL, [IsActive] YESNO NOT NULL)", dbFailOnError
    db.Execute "CREATE TABLE [Members] ([MemberID] COUNTER CONSTRAINT [pk_Members] PRIMARY KEY, [MemberCode] TEXT(30) NOT NULL, [FullName] TEXT(120) NOT NULL, [Phone] TEXT(30), [Email] TEXT(120), [RegisteredAt] DATETIME NOT NULL, [IsActive] YESNO NOT NULL)", dbFailOnError
    db.Execute "CREATE TABLE [AppUsers] ([UserID] COUNTER CONSTRAINT [pk_AppUsers] PRIMARY KEY, [Username] TEXT(60) NOT NULL, [PasswordHash] TEXT(255) NOT NULL, [UserRole] TEXT(30) NOT NULL, [IsActive] YESNO NOT NULL)", dbFailOnError
    db.Execute "CREATE TABLE [Loans] ([LoanID] COUNTER CONSTRAINT [pk_Loans] PRIMARY KEY, [BookID] LONG NOT NULL, [MemberID] LONG NOT NULL, [IssueDate] DATETIME NOT NULL, [DueDate] DATETIME NOT NULL, [ReturnDate] DATETIME, [FineAmount] CURRENCY NOT NULL, [IssuedBy] LONG NOT NULL, [ReturnedBy] LONG)", dbFailOnError
    db.Execute "CREATE TABLE [Settings] ([SettingID] COUNTER CONSTRAINT [pk_Settings] PRIMARY KEY, [SettingKey] TEXT(60) NOT NULL, [SettingValue] TEXT(120) NOT NULL)", dbFailOnError
    db.Execute "CREATE TABLE [AuditLogs] ([AuditID] COUNTER CONSTRAINT [pk_AuditLogs] PRIMARY KEY, [UserID] LONG NOT NULL, [ActionName] TEXT(70) NOT NULL, [EntityName] TEXT(50) NOT NULL, [RecordID] LONG NOT NULL, [EventAt] DATETIME NOT NULL)", dbFailOnError

    db.Execute "ALTER TABLE [Loans] ADD CONSTRAINT [fk_Loan_Book] FOREIGN KEY ([BookID]) REFERENCES [Books] ([BookID])", dbFailOnError
    db.Execute "ALTER TABLE [Loans] ADD CONSTRAINT [fk_Loan_Member] FOREIGN KEY ([MemberID]) REFERENCES [Members] ([MemberID])", dbFailOnError
    db.Execute "ALTER TABLE [Loans] ADD CONSTRAINT [fk_Loan_IssuedBy] FOREIGN KEY ([IssuedBy]) REFERENCES [AppUsers] ([UserID])", dbFailOnError
    db.Execute "ALTER TABLE [Loans] ADD CONSTRAINT [fk_Loan_ReturnedBy] FOREIGN KEY ([ReturnedBy]) REFERENCES [AppUsers] ([UserID])", dbFailOnError
    db.Execute "ALTER TABLE [AuditLogs] ADD CONSTRAINT [fk_Audit_User] FOREIGN KEY ([UserID]) REFERENCES [AppUsers] ([UserID])", dbFailOnError

    db.Execute "CREATE UNIQUE INDEX [ux_BookCode] ON [Books] ([BookCode])", dbFailOnError
    db.Execute "CREATE UNIQUE INDEX [ux_MemberCode] ON [Members] ([MemberCode])", dbFailOnError
    db.Execute "CREATE UNIQUE INDEX [ux_Username] ON [AppUsers] ([Username])", dbFailOnError
    db.Execute "CREATE UNIQUE INDEX [ux_Settings] ON [Settings] ([SettingKey])", dbFailOnError
    db.Execute "CREATE INDEX [ix_Loan_Book_Return] ON [Loans] ([BookID],[ReturnDate])", dbFailOnError
    db.Execute "CREATE INDEX [ix_Loan_Due_Return] ON [Loans] ([DueDate],[ReturnDate])", dbFailOnError

    ' All seeded names, books and member contacts below are fictitious demo data.
    db.Execute "INSERT INTO [Books] ([BookCode],[Title],[Author],[Category],[ISBN],[TotalCopies],[IsActive]) VALUES ('BK-001','Introduction to Computing','A. Mwangi','Information Technology','9780000000011',4,True)", dbFailOnError
    db.Execute "INSERT INTO [Books] ([BookCode],[Title],[Author],[Category],[ISBN],[TotalCopies],[IsActive]) VALUES ('BK-002','Database Fundamentals','J. Otieno','Information Technology','9780000000028',3,True)", dbFailOnError
    db.Execute "INSERT INTO [Books] ([BookCode],[Title],[Author],[Category],[ISBN],[TotalCopies],[IsActive]) VALUES ('BK-003','Business Communication Basics','M. Wanjiku','Business','9780000000035',2,True)", dbFailOnError
    db.Execute "INSERT INTO [Books] ([BookCode],[Title],[Author],[Category],[ISBN],[TotalCopies],[IsActive]) VALUES ('BK-004','Fundamentals of Mathematics','K. Kamau','Mathematics','9780000000042',3,True)", dbFailOnError
    db.Execute "INSERT INTO [Books] ([BookCode],[Title],[Author],[Category],[ISBN],[TotalCopies],[IsActive]) VALUES ('BK-005','Research Methods for Students','L. Achieng','Research','9780000000059',2,True)", dbFailOnError
    db.Execute "INSERT INTO [Books] ([BookCode],[Title],[Author],[Category],[ISBN],[TotalCopies],[IsActive]) VALUES ('BK-006','Principles of Management','P. Njeri','Business','9780000000066',2,True)", dbFailOnError
    db.Execute "INSERT INTO [Members] ([MemberCode],[FullName],[Phone],[Email],[RegisteredAt],[IsActive]) VALUES ('MEM-001','Demo Member One','0700000001','member1@example.com',Now(),True)", dbFailOnError
    db.Execute "INSERT INTO [Members] ([MemberCode],[FullName],[Phone],[Email],[RegisteredAt],[IsActive]) VALUES ('MEM-002','Demo Member Two','0700000002','member2@example.com',Now(),True)", dbFailOnError
    db.Execute "INSERT INTO [Settings] ([SettingKey],[SettingValue]) VALUES ('FinePerDay','0.00')", dbFailOnError

    MsgBox "Hekima Library database created!" & vbCrLf & _
           "Close Access before starting Visual Studio." & vbCrLf & _
           "The application will ask you to create an administrator.", vbInformation
    Exit Sub
SetupError:
    MsgBox "Setup stopped: " & Err.Description & vbCrLf & _
           "If tables were partly created, make a NEW blank database and rerun setup.", vbCritical
End Sub

Private Function TableExists(ByVal tableName As String) As Boolean
    Dim t As DAO.TableDef
    For Each t In CurrentDb.TableDefs
        If t.Name = tableName Then
            TableExists = True
            Exit Function
        End If
    Next t
End Function
