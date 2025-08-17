using System;
using System.Windows.Forms;
using CyberSecAppli;

namespace CyberSecurityApp
{
    internal class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            // CLI Introduction
            MyApp.DisplayTitle();
            MyApp.Welcome();

            string username, password;
            MyApp2.RegisterUser(out username, out password);
            MyApp2.LoginUser();

            MyApp2.UserDetails();

            // Step 1: Task Assistant
            Console.WriteLine("\nLaunching Task Assistant...");
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());

            // Step 2: Quiz Mini Game
            Console.Clear();
            Console.WriteLine("\nTask Assistant closed. Now launching the Cybersecurity Quiz Mini Game...");
            using (QuizForm quiz = new QuizForm())
            {
                quiz.ShowDialog();
            }

            // Step 3: Console Chat/Assistant
            Console.Clear();
            Console.WriteLine("\nQuiz completed. Now launching the Cybersecurity ChatBox...");
            MyApp2.CyberSecurityAssistant();

            // Exit Message
            Console.WriteLine("\nThank you for using the Cybersecurity Awareness Bot!");
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
