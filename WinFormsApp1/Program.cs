// File: Program.cs
// Application entry point: starts the WinForms application.

using System;
using System.Windows.Forms;

namespace TuDienN
{
    static class Program
    {
        // Main: application entry point
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // Start main form
            Application.Run(new Form1());
        }
    }
}