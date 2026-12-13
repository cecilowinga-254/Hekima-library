using System.Windows.Forms;
using HekimaLibrarySystem.Forms;
using HekimaLibrarySystem.Services;

namespace HekimaLibrarySystem;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        try
        {
            Db.VerifySetup();
            Application.Run(new LoginForm());
        }
        catch (Exception ex)
        {
            MessageBox.Show("The Hekima Library database could not be opened.\n\n" + ex.Message +
                "\n\nSee README.md for the Access setup instructions.",
                "Database setup needed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
