# Editable source notes

The interface is built in ordinary C# files, not WinForms designer-generated `.Designer.cs` files. You can edit or replace the code in Visual Studio's editor and rebuild. Make a copy of each file first.

- Main navigation and screen layouts: `Forms/MainForm.cs`
- Purple/deep-plum theme and reusable controls: `Forms/Theme.cs`
- Login and creating the first admin: `Forms/LoginForm.cs`
- Form field layout: `Forms/EntryDialog.cs`
- Book, member, loan, user and report logic: `Services/LibraryService.cs`
- Microsoft Access connection, SQL and password hashing: `Services/Db.cs`
- Database schema and fictional starter data: `Database/SetupHekimaLibrary.bas`

This edition uses the five colours approved in the Simba Hotel project: Deep Plum `#38264A`, Purple `#7651A6`, Lilac `#DCCCED`, Sage `#D9E5DF`, White `#FFFFFF`. Change the five colour declarations in `Forms/Theme.cs` to restyle all screens.

The project targets .NET 8 Windows Forms and does not run on a Mac/Linux desktop without Windows. This is an application source package, not a prebuilt executable or `.accdb` database.
