using flpybirddemo;
using System;
using System.Windows.Forms;

namespace FlappyBirdClone   // <- burayı proje namespace’inle eşitle
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1()); // Form1 aynı namespace içinde olmalı
        }
    }
}
