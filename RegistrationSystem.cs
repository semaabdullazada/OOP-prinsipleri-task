namespace EncapsulationTask
{
    internal class RegistrationSystem
    {
        private User[] users= new User[1000];
        private int count=0;

        public void AddUsers(User user)
        {
            if (count < users.Length)
            {
            users[count] = user;
            count++;
                Console.WriteLine("Istifadeci ugurla elave edildi");
            }
        }

        public void ShowAllUSers()
        {
            for (int i = 0; i < count; i++)
            {
                users[i].ShowInfo();
                //users[i].Register();
                Console.WriteLine("________________");
            }
            }
    }
}
