namespace _1KB9_GitDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var kettle = new Kettle("Чайник");
            var toaster = new Toaster("Тостер");
            kettle.TurnOn();
            kettle.Boil();
            toaster.TurnOn();
            toaster.Toast();
        }
    }
    public class Device
    {
        public string Name { get; set; } = string.Empty;
        public Device(string name) { Name = name; }
        public void TurnOn() => Console.WriteLine("Устройство включено.");
    }
    public class Kettle : Device
    {
        public Kettle(string name) : base(name) { }
        public void Boil() => Console.WriteLine($"{Name} кипятит воду.");
    }
    public class Toaster : Device
    {
        public Toaster(string name) : base(name) { }
        public void Toast() => Console.WriteLine($"{Name} поджаривает хлеб.");
    }
}
