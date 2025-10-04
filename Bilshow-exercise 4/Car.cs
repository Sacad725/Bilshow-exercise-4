

namespace Bilshow_exercise_4
{    
    // skapat bil klass som ska ha 3 attributer som är brand,model och color
    internal class Car
    {
        
        
            public string Brand;  
            public string Model;   
            public string Color;   

            // metod som frågar användaren om info om bilen
            public void ReadInfo()
            {
                Console.WriteLine("Vilket märke har bilen? ");
                Brand = Console.ReadLine();

                Console.WriteLine("Vilken modell har bilen? ");
                Model = Console.ReadLine();

                Console.WriteLine("Vilken färg har bilen? ");
                Color = Console.ReadLine();
            }

            // metod som skriver ut info
            public void ShowCar()
            {
                Console.WriteLine($"Din bil är  {Brand} {Model} {Color}.");
            }
        }
    }

