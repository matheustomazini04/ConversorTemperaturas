namespace ConversorTemperaturas
{
    internal class Program
    {
        static void Main(string[] args)
        {
               double celsius, fahrenheit, kelvin;

            Console.WriteLine("Conversor de Temperaturas");
            Console.Write("Insira a temperatura em celsius: ");
            celsius = double.Parse(Console.ReadLine());
            Console.WriteLine("-------------------------------------------------");


            fahrenheit = (celsius * 9 / 5) + 32;
            kelvin = celsius + 273.15;  

            Console.WriteLine(celsius + " Graus Celsius = " + fahrenheit + " graus fahfahrenheit");
            Console.WriteLine(celsius + " Graus Celsius = " + kelvin + " graus kelvin");
            Console.WriteLine("-------------------------------------------------");
            Console.ReadKey();

        }
    }
}
