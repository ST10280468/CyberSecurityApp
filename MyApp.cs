using System;
using System.Collections.Generic;
using System.Media;
using System.Text.RegularExpressions;
using System.Threading;

namespace CyberSecAppli
{
    internal class MyApp
    {
        static int attempts = 0;
        static List<string> userInterests = new List<string>();

        public static void DisplayTitle()
        {
            Console.WriteLine("═════════════════════════════════════════════════════");
            Console.WriteLine("      WELCOME TO THE CYBERSECURITY AWARENESS BOT      ");
            Console.WriteLine("═════════════════════════════════════════════════════");
        }

        public static void Welcome()
        {
            try
            {
                string filePath = @"C:\\Users\\lab_services_student\\source\\repos\\CyberSecurityApp\\IntroMessage.wav";

                // ASCII Cyber face
                Console.WriteLine("     *****     ");
                Console.WriteLine("   *       *   ");
                Console.WriteLine("  *  *   *  *  ");
                Console.WriteLine(" *     ^     * ");
                Console.WriteLine(" *   \\___// * ");
                Console.WriteLine("  *         *  ");
                Console.WriteLine();

                // Captions
                string[] captions = new string[]
                {
                    "Hello! Welcome to the Cybersecurity Awareness Bot",
                    "I'm here to help you",
                    "Stay safe online"
                };

                // Play the intro audio
                SoundPlayer player = new SoundPlayer(filePath);
                player.Play();

                // Show captions with animation
                foreach (string line in captions)
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    foreach (char c in line)
                    {
                        Console.Write(c);
                        Thread.Sleep(75); // Typing effect
                    }
                    Console.ResetColor();
                    Console.WriteLine();
                    Thread.Sleep(1000); // Pause between lines
                }

                // Question interaction loop
                while (attempts < 3)
                {
                    Console.Write("\n Hi, ask about me!: ");
                    string question = Console.ReadLine()?.ToLower();

                    Console.WriteLine("\n------------------------------------------\n");

                    bool knownResponse = false;

                    if (question.Contains("how are you"))
                    {
                        Console.WriteLine("I'm great, thanks! I'm just a bot, but I'm always here to help you stay secure!\n");
                        knownResponse = true;
                    }
                    else if (question.Contains("what is your purpose"))
                    {
                        Console.WriteLine("I help you learn about cybersecurity, password safety, and secure browsing.\n");
                        knownResponse = true;
                    }
                    else if (question.Contains("what can i ask you about"))
                    {
                        Console.WriteLine("You can ask about online safety, phishing protection, and strong passwords!\n");
                        knownResponse = true;
                    }

                    if (!knownResponse)
                    {
                        // No known response, so detect sentiment and fallback
                        DetectUserSentiment(question);

                        if (question.Contains("interested in") || question.Contains("i like") || question.Contains("my interests"))
                        {
                            if (!userInterests.Contains("cybersecurity"))
                            {
                                userInterests.Add("cybersecurity");
                            }
                            RespondWithInterests();
                        }
                        else if (userInterests.Count > 0)
                        {
                            RespondWithInterests();
                        }
                        else
                        {
                            HandleUnknownInput();
                        }
                    }

                    Console.WriteLine("==========================================\n");

                    attempts++;

                    if (attempts < 3)
                    {
                        Console.Write("Do you want to ask another question? (yes/no): ");
                        string response = Console.ReadLine()?.ToLower();
                        if (response != "yes")
                        {
                            break;
                        }
                    }
                }

                Console.WriteLine("\nThanks for interacting with me! Have a secure day.");
                Console.WriteLine("=================================================\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred while playing the voice message: " + ex.Message);
            }
        }

        private static void RespondWithInterests()
        {
            if (userInterests.Count > 0)
            {
                Console.WriteLine($" Since you're interested in {string.Join(", ", userInterests)}, here's a related tip or explanation:");
                // You can add more tailored content here if you want
            }
            else
            {
                Console.WriteLine(" Let me know what you're interested in, and I'll try to tailor the info for you!");
            }
        }

        private static void DetectUserSentiment(string input)
        {
            string lower = input.ToLower();

            if (lower.Contains("worried") || lower.Contains("anxious") || lower.Contains("scared"))
            {
                Console.WriteLine(" It's okay to feel that way. Cyber threats can be intimidating, but you're not alone.");
            }
            else if (lower.Contains("frustrated") || lower.Contains("confused"))
            {
                Console.WriteLine(" That sounds frustrating. Let's break things down together.");
            }
            else if (lower.Contains("curious") || lower.Contains("interested"))
            {
                Console.WriteLine(" Curiosity is great for learning! Let's explore that topic further.");
            }
            else
            {
                Console.WriteLine(" Thanks for sharing how you feel! Let’s keep going.");
            }
        }

        private static void HandleUnknownInput()
        {
            Console.WriteLine(" I’m not sure I understand that. Can you try rephrasing or ask about another cybersecurity topic?");
        }
    }
}
