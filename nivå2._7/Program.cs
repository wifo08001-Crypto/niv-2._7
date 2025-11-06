using System;
namespace nivå2._7
{
    class program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Skriv en sträng");
            string Sträng = Console.ReadLine();
            Console.WriteLine("Skriv en sträng med endast två tecken");
            string Tecken = Console.ReadLine();
            char Tecken1 = Tecken[0];
            char Tecken2 = Tecken[1];
            bool Tecken1F = false;
            bool Tecken2F = false;
            for (int i = 0; i < Sträng.Length; i++)
            {
                if (Sträng[i] == Tecken1)
                {
                    Tecken1F = true;
                }
                if (Sträng[1] == Tecken2)
                {
                    Tecken2F = true;
                }

            }
            if (Tecken1F && Tecken2F)
            {
                Console.WriteLine("Den andra strängen är med i den första.");
            }
            else
            {
                Console.WriteLine("Den andra strängen är inte med i den första.");
            }
        }
    }
}