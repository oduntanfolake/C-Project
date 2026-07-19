namespace Registration
{
    class Program
    {
        static void Main(string[] args)
     {
         Console.WriteLine("--------- Hello, World! -------- \n\n");
         string real_servicename = create_servicename();
            string real_password = create_password();
            int score_lessrisky = CheckingPassword(ref real_password);
            DisplayStrength(score_lessrisky);
            string new_password = Encrypt(real_password);
            SavingCredentials(real_servicename, new_password);
        }
        static string create_servicename()
        {
            Console.WriteLine("What is your service name: ");
            string service_name = Console.ReadLine();
            return service_name;
        } //Running time function of O(1)
        static string create_password()
        {
            Console.WriteLine("Create your password");
            Console.WriteLine("Note: Password must be at least 8 characters long,at most 12 characters long and contain at least one uppercase letter, one lowercase letter, one number, and one special character.");
            string password = Console.ReadLine();
            return password;
        }  //Running time function of O(1)
        public static int CheckingPassword(ref string password)
        {
            string rareLetters = "QXZJVKYqxzjvky";
            string rareSpecials = "^~`|%&";
            while (true)
            {
                if (password.Length < 8 || password.Length > 12)
                {
                    password = create_password();
                    continue;
                }
                bool has_uppercase = false;
                bool has_lowercase = false;
                bool has03 = false;
                bool hasSpecial = false;
                int score = 0;
                int specialCount = 0;
                int rareLetterCount = 0;
                int rareSpecialCount = 0;
                HashSet<char> digits = new HashSet<char>();
                foreach (char letter in password)
                {
                    if ("ABCDEFGHIJLMOPQRSTUVWXYZ".Contains(letter))
                        has_uppercase = true;
                    if ("abcdefghijklmnopqrstuvwxyz".Contains(letter))
                        has_lowercase = true;
                    if ("0123".Contains(letter))
                    {
                        has03 = true;
                        digits.Add(letter);
                    }
                    if (!char.IsLetterOrDigit(letter))
                    {
                        hasSpecial = true;
                        specialCount++;
                        if (rareSpecials.Contains(letter))
                            rareSpecialCount++;
                    }
                    if (rareLetters.Contains(letter))
                        rareLetterCount++;
                }
                bool passCondition = has_uppercase && has03 && hasSpecial && has_lowercase;
                if (!passCondition)
                {
                    password = create_password();
                    continue;
                }
                score += password.Length - 8;
                score += 6;
                if (has_uppercase)
                    score += 5;
                if (has_lowercase)
                    score += 5;
                score += Math.Min(rareLetterCount * 5, 10);
                score += Math.Min(digits.Count * 5, 20);
                score += Math.Min(specialCount * 10, 30);
                score += Math.Min(rareSpecialCount * 10, 20);
                return score;
            }
        } //Running time function of O(n square)
        public static void DisplayStrength(int score)
        {
            Console.WriteLine("The strength of your password being less able to hack is " + score + "%");

            if (score >= 90)
                Console.WriteLine("This is a Very Strong Password");

            else if (score >= 70)
                Console.WriteLine("This is a Strong Password");

            else if (score >= 50)
                Console.WriteLine("This a Mediumly rated Password");

            else
            {
                Console.WriteLine("This is a Weak Password");
                Console.WriteLine("Do you want to change the password since it is high risk of beimg hacked?: ");
                String change_password = Console.ReadLine();
                if (change_password != null && change_password == "yes")
                {
                    create_password();
                }
            }

        } //Running time function of O(1)
        static string Encrypt(string word)
        {
            string result = "";

            foreach (char letter in word)
            {
                if (letter >= 'a' && letter <= 'z')
                {
                    char newLetter = (char)(((letter - 'a' + 5) % 26) + 'a');
                    result += newLetter;
                }
                else if (letter >= 'A' && letter <= 'Z')
                {
                    char newLetter = (char)(((letter - 'A' + 5) % 26) + 'A');
                    result += newLetter;
                }
                else
                {
                    result += letter; // Keep spaces, numbers, punctuation
                }
            }
            foreach (char letter in word)
            {
                if (letter >= '0' && letter <= '9')
                {
                    char newLetter = (char)(((letter - '0' + 5) % 10) + '0');
                    result += newLetter;
                }
                else
                {
                    result += letter; // Keep spaces, numbers, punctuation
                }
            }

            return result;
        } //Running time function of O(n)
        static void SavingCredentials(string serviceName, string password)
        {
            string fileName = "Credentials.txt";

            string record = serviceName + "|" + password;

            File.AppendAllText(fileName, record + Environment.NewLine);
        }
    }
}
