using EncapsulationTask;
RegistrationSystem data = new RegistrationSystem();

bool IsContinue = true;

while (IsContinue)
{
    Console.WriteLine("1 - Admin Qeydiyyati");
    Console.WriteLine("2 - Shagird Qeydiyyati");
    Console.WriteLine("3 - Butun istifadecileri goster");
    Console.WriteLine("0 - cixis");


    Console.WriteLine("Secimini daxil edin: ");
    int choice = int.Parse(Console.ReadLine());

    switch (choice)
    {
        case 1:
            Admin admin = new Admin();

            Console.WriteLine("Adinizi daxil edin: ");
            admin.Name = Console.ReadLine();
            Console.WriteLine("Mailinizi daxil edin: ");
            admin.Email = Console.ReadLine();
            Console.WriteLine("Shifrenizi daxil edin: ");
            admin.Password = Console.ReadLine();
            //Console.WriteLine("Netice___________________");
            data.AddUsers(admin);
            admin.Register();
            Console.WriteLine("   ");

            break;

        case 2:
            Student student = new Student();

            Console.WriteLine("Adinizi daxil edin: ");
            student.Name = Console.ReadLine();
            Console.WriteLine("Mailinizi daxil edin: ");
            student.Email = Console.ReadLine();
            Console.WriteLine("Shifrenizi daxil edin: ");
            student.Password = Console.ReadLine();
            
            data.AddUsers(student);
            student.Register();
            Console.WriteLine("");
            break;

        case 3:
            Console.WriteLine("Netice");
            Console.WriteLine("");

            data.ShowAllUSers();
            Console.WriteLine("");

            break;

        case 0:

            IsContinue = false;
            Console.WriteLine("Cixis");
            break;

        default: Console.WriteLine("\nSehv secim etmisiz");
        break;
    }
}
