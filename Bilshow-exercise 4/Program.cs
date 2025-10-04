namespace Bilshow_exercise_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Klass Car med Brand, Model, Color.
            //ReadInfo() frågar användaren om bilen.
            //ShowCar() skriver ut:
            //“Din bil är en röd Volvo V70.”

            // jag skapar objekt av biklassen och skriver ut bil 1
            Car car1 = new Car();
            car1.ReadInfo();
            car1.ShowCar();

            // bil 2
            Car car2 = new Car();
            car2.ReadInfo();
            car2.ShowCar();

            // billshow
            Console.WriteLine($"Völkommen bil show {car1} {car2}");
            car1.ShowCar();
            car2.ShowCar();

        }
    }
}
