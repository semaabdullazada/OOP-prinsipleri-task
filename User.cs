namespace EncapsulationTask
{
    internal abstract class User
    {
        private string name;
        private string email;
        private string password;

        public string Name
        {
            get
            { return name; }
            set
            { name = value; }
        }

        public string Email
        {
            get
            { return email; }
            set
            {
                while (!ValidateMail(value)) {
                    Console.WriteLine("Email Ugursuzdur yeniden daxil edin");
                    value = Console.ReadLine();
                }
                email = value;
                Console.WriteLine("Emailiniz ugurludur");
            }
        }

        public string Password
        {
            get { return password; }
            set
            {

                while (!ValidatePassword(value))
                {
                    Console.WriteLine("Yeniden daxil edin:\n En az 6 karakter,1 boyuk herf ve 1simvol olmalidir:  ");
                    value = Console.ReadLine();
                }
                password = value;
                Console.WriteLine("Password ugurludur");
            }
        }

        protected bool ValidatePassword(string password)
        {
            if (string.IsNullOrEmpty(password) || password.Length < 6)
            {
                return false;
            }
            bool hasUpper = false;
            bool hasSymbol = false;

            foreach (char c in password)
            {
                if (char.IsUpper(c))
                {
                    hasUpper = true;
                }
                if (!char.IsLetterOrDigit(c))
                {
                    hasSymbol = true;
                }
            }
            return hasUpper && hasSymbol;
        }

        protected bool ValidateMail(string email)
        {
            if (string.IsNullOrEmpty(email) || !email.Contains("@") || !email.Contains("."))
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        public abstract void Register();
        public virtual void ShowInfo()
        {
            Console.WriteLine("Ad: " + Name);
            Console.WriteLine("Email: " + Email);
        }

    }
}
    

    