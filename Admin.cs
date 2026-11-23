namespace EncapsulationTask
{
    internal class Admin : User
    {
        public int StudentNumber { get; set; }

        public override void Register()
        {
            Console.WriteLine("Qeydiyyati ugurludur");
        }
    }
}
