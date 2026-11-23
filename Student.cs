namespace EncapsulationTask
{
    internal class Student : User
    {
        public int StudentNumber { get; set; }

    

        public override void Register()
        {
            Console.WriteLine("Sagird qeydiyyati ugurludur");
        }
    }
}
