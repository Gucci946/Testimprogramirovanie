using System.Text;

namespace Naidis_IKTpv25
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Tere!");
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("1. osa Alam funktsioonid");
            //Console.BackgroundColor = ConsoleColor.Blue;
            //Console.ForegroundColor = ConsoleColor.Red;

            string tekst = "Tere!";
            Console.WriteLine($"oli loodud muutuja tekst, mis võrdub: {tekst}");
            Console.WriteLine($"oli loodud muutuja tekst, mis võrdub: {0}", tekst);
            Console.WriteLine("Mis on sinu nimi?");
            string Nimi = Console.ReadLine();
            Console.WriteLine("Kui vana sa oled?");
            try
            {
                int vanus = int.Parse(Console.ReadLine());
                Console.WriteLine($"Tere {Nimi}. sa oled {vanus} aastat vana");
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
            try
            {
                Console.WriteLine("Arv 1:");
                float a = float.Parse(Console.ReadLine());
                Console.WriteLine("Arv 2:");
                float b = float.Parse(Console.ReadLine());
                float vastus = nf.Summa(a, b);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }

    }
}