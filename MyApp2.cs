using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace CyberSecurityApp
{
    internal class MyApp2
    {
        private static Dictionary<string, Action> topicResponses = new Dictionary<string, Action>(StringComparer.OrdinalIgnoreCase)
        {
            { "password", CyberSecurityTopics.ExplainPasswordSafety },
            { "phishing", CyberSecurityTopics.ExplainPhishing },
            { "browsing", CyberSecurityTopics.ExplainSafeBrowsing },
            { "vpn", CyberSecurityTopics.ExplainVPN },
            { "social engineering", CyberSecurityTopics.ExplainSocialEngineering },
            { "malware", CyberSecurityTopics.ExplainMalware },
            { "update", CyberSecurityTopics.ExplainSoftwareUpdates },
            { "wifi", CyberSecurityTopics.ExplainPublicWiFi },
            { "2fa", CyberSecurityTopics.ExplainTwoFactor },
            { "email", CyberSecurityTopics.ExplainEmailSecurity }
        };

        private static HashSet<string> userInterests = new HashSet<string>();

        public static void Main(string[] args)
        {
            string username, password;

            RegisterUser(out username, out password);

            // Only use username for login (email)
            LoginUser();

            UserDetails();

            CyberSecurityAssistant();
        }

        public static void RegisterUser(out string username, out string password)
        {
            while (true)
            {
                Console.Write("Enter username (must start with 'ST'): ");
                username = Console.ReadLine();

                if (!username.StartsWith("ST"))
                {
                    Console.WriteLine("Invalid username! It must start with 'ST' \n");
                    continue;
                }

                Console.Write("Enter password (min 8 chars, 1 upper, 1 lower, 1 number, 1 special char): ");
                password = Console.ReadLine();

                if (IsValidPassword(password))
                {
                    Console.WriteLine("User registered successfully!\n");
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid password! Ensure it meets all the requirements.\n");
                }
            }
        }

        private static bool IsValidPassword(string password)
        {
            return password.Length >= 8 &&
                   Regex.IsMatch(password, "[A-Z]") &&
                   Regex.IsMatch(password, "[a-z]") &&
                   Regex.IsMatch(password, "[0-9]") &&
                   Regex.IsMatch(password, @"[\W_]");
        }

        public static void LoginUser()
        {
            while (true)
            {
                Console.Write("Enter your student email: ");
                string email = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(email) &&
                    email.IndexOf("ST", StringComparison.OrdinalIgnoreCase) >= 0 &&
                    email.EndsWith("@vcconnect.edu.za", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("\nLogin Successful! Welcome!");
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid email! Email must contain 'ST' and end with '@vcconnect.edu.za'. Try again.\n");
                }
            }
        }


        public static void UserDetails()
        {
            Console.Write("\nEnter your first name: ");
            string name = Console.ReadLine();

            Console.Write("Enter your surname: ");
            string surname = Console.ReadLine();

            Console.WriteLine($"\nHi, {name} {surname}!\n");
        }

        private static void AddUserInterest(string interest)
        {
            if (userInterests.Add(interest.ToLower()))
                Console.WriteLine($"Great! I'll remember that you're interested in {interest}.");
            else
                Console.WriteLine($"You're still interested in {interest}. Got it!");
        }

        private static void RespondWithInterests()
        {
            if (userInterests.Count > 0)
                Console.WriteLine($"Since you're interested in {string.Join(", ", userInterests)}, here's something related.");
            else
                Console.WriteLine("Let me know what you're interested in, and I'll customize the tips for you!");
        }

        private static void DetectUserSentiment(string input)
        {
            string lower = input.ToLower();
            if (lower.Contains("worried") || lower.Contains("anxious") || lower.Contains("scared"))
                Console.WriteLine("It's okay to feel that way. Cyber threats are serious, but you're taking the right steps.");
            else if (lower.Contains("frustrated") || lower.Contains("confused"))
                Console.WriteLine("That sounds frustrating. Let’s make things easier to understand together.");
            else if (lower.Contains("curious") || lower.Contains("interested"))
                Console.WriteLine("Curiosity is the best way to learn. Let’s dive in!");
            else
                Console.WriteLine("Thanks for sharing. Let’s keep going!");
        }

        private static void HandleUnknownInput()
        {
            Console.WriteLine("I’m not sure I understand that. Try asking about a cybersecurity topic like passwords or phishing.");
        }

        private static void RespondToCustomQuestion(string input)
        {
            foreach (var keyword in topicResponses.Keys)
            {
                if (input.Contains(keyword))
                {
                    topicResponses[keyword]();
                    return;
                }
            }

            HandleUnknownInput();
        }

        public static void CyberSecurityAssistant()
        {
            Console.Clear();
            Console.WriteLine("Welcome to the Cybersecurity ChatBox! \n");

            string[] exitKeywords = { "exit", "quit", "bye", "goodbye", "stop" };

            while (true)
            {
                Console.WriteLine("Ask a cybersecurity question or tell me what you're interested in.");
                Console.WriteLine("For example: 'Tell me about VPNs', 'I'm interested in phishing', or 'exit' to quit.\n");

                Console.Write("Your question: ");
                string input = Console.ReadLine()?.ToLower().Trim();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Please enter something.");
                    continue;
                }

                DetectUserSentiment(input);

                if (Array.Exists(exitKeywords, word => input.Contains(word)))
                {
                    Console.WriteLine("\nThank you for using the Cybersecurity Assistant. Stay safe online!");
                    break;
                }

                if (input.Contains("interested in"))
                {
                    string interest = input.Replace("interested in", "").Trim();
                    AddUserInterest(interest);
                    continue;
                }

                RespondToCustomQuestion(input);
                RespondWithInterests();

                Console.WriteLine("\nPress Enter to continue...");
                Console.ReadLine();
                Console.Clear();
            }
        }
    }
}
