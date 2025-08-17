using System;
using System.Collections.Generic;

namespace CyberSecurityApp
{
    internal static class CyberSecurityTopics
    {
        private static readonly Random _rand = new Random();

        private static readonly List<string> PasswordTips = new List<string>
        {
            "Use a mix of uppercase, lowercase, numbers, and symbols.",
            "Avoid using the same password for multiple accounts.",
            "Never include personal info like your name or birthday.",
            "Consider a reputable password manager to generate and store passwords."
        };

        private static readonly List<string> PhishingTips = new List<string>
        {
            "Be cautious of unexpected emails asking for login details.",
            "Hover over links before clicking to check if the URL is legitimate.",
            "Avoid downloading attachments from unknown senders.",
            "Check for spelling errors and poor grammar—they’re common in scam emails.",
            "Legit companies never ask for sensitive info via email."
        };

        private static readonly List<string> BrowsingTips = new List<string>
        {
            "Stick to HTTPS websites—look for the padlock icon in your address bar.",
            "Avoid clicking on pop-ups or ads that seem too good to be true.",
            "Keep your browser and plugins updated to patch security holes.",
            "Use browser extensions that block trackers and malicious scripts."
        };

        private static readonly List<string> VpnTips = new List<string>
        {
            "A VPN encrypts your internet traffic and hides your IP address.",
            "Use a trusted VPN provider—free services can log or sell your data.",
            "Enable your VPN automatically when you connect to public Wi-Fi.",
            "Be aware that some sites may block known VPN IP ranges."
        };

        private static readonly List<string> SocialEngineeringTips = new List<string>
        {
            "Be skeptical of unsolicited requests for help or money.",
            "Verify requests by contacting the person through a known channel.",
            "Never share OTPs or account credentials, even if someone claims urgency.",
            "Attackers often impersonate IT support—double-check first."
        };

        private static readonly List<string> MalwareTips = new List<string>
        {
            "Keep your antivirus and anti-malware software up to date.",
            "Only download software from official sources or app stores.",
            "Be cautious when opening email attachments—even from friends.",
            "Run regular system scans and remove anything suspicious."
        };

        private static readonly List<string> UpdateTips = new List<string>
        {
            "Install operating system updates as soon as they're available.",
            "Enable automatic updates for your apps and firmware.",
            "Outdated software is the #1 entry point for attackers.",
            "Review patch notes to understand what vulnerabilities were fixed."
        };

        private static readonly List<string> WifiTips = new List<string>
        {
            "Avoid logging into sensitive accounts on public Wi-Fi.",
            "If you must use public Wi-Fi, always turn on your VPN.",
            "Disable file sharing and network discovery on your device.",
            "Forget the network after you’re done to prevent auto-reconnect."
        };

        private static readonly List<string> TwoFactorTips = new List<string>
        {
            "Use an authenticator app (e.g., Google Authenticator) instead of SMS when possible.",
            "Always have backup codes stored in a secure place.",
            "Enable 2FA on all accounts that support it—email, banking, social media, etc.",
            "Consider a hardware security key for the highest level of protection."
        };

        private static readonly List<string> EmailSecurityTips = new List<string>
        {
            "Don’t open attachments from unknown or unexpected senders.",
            "Verify links by hovering over them before you click.",
            "Use email filtering to send suspected spam to a separate folder.",
            "Enable SPF, DKIM, and DMARC on your own domain if you run one."
        };

        private static string BuildParagraph(List<string> tips)
        {
            return string.Join(" ", tips);
        }

        public static void ExplainPasswordSafety() =>
            Console.WriteLine(" Password Safety: " + BuildParagraph(PasswordTips));

        public static void ExplainPhishing() =>
            Console.WriteLine(" Phishing Awareness: " + BuildParagraph(PhishingTips));

        public static void ExplainSafeBrowsing() =>
            Console.WriteLine("Safe Browsing: " + BuildParagraph(BrowsingTips));

        public static void ExplainVPN() =>
            Console.WriteLine("VPN Usage: " + BuildParagraph(VpnTips));

        public static void ExplainSocialEngineering() =>
            Console.WriteLine("Social Engineering: " + BuildParagraph(SocialEngineeringTips));

        public static void ExplainMalware() =>
            Console.WriteLine(" Malware Protection: " + BuildParagraph(MalwareTips));

        public static void ExplainSoftwareUpdates() =>
            Console.WriteLine("Software Updates: " + BuildParagraph(UpdateTips));

        public static void ExplainPublicWiFi() =>
            Console.WriteLine(" Public Wi-Fi Risks: " + BuildParagraph(WifiTips));

        public static void ExplainTwoFactor() =>
            Console.WriteLine("Two-Factor Auth: " + BuildParagraph(TwoFactorTips));

        public static void ExplainEmailSecurity() =>
            Console.WriteLine(" Email Security: " + BuildParagraph(EmailSecurityTips));


        public static string GetRandomTip(List<string> tips)
        {
            int idx = _rand.Next(tips.Count);
            return tips[idx];
        }
    }
}
