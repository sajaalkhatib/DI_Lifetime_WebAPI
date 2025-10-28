namespace DI_Lifetime_WebAPI.Models
{
    public class Car
    {
        private Engine _engine = new Engine();

        public void Drive()
        {
            _engine.Start();
            Console.WriteLine("Car is driving...");
        }
    }
}
