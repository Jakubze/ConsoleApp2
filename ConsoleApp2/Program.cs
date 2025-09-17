
class Program
{
    static void Main(string[] args)
    {

        Console.Write("5: ");
        int inputTall = int.Parse(Console.ReadLine());

        if (inputTall > 0)
        {
            Console.WriteLine("Tallet er positivt");
        }
        else if (inputTall < 0)
        {
            Console.WriteLine("Tallet er negativt");
        }
        else
        {
            Console.WriteLine("Tallet er null");
        }

        int nedtelling = 5;
        Console.WriteLine("Nedtelling:");
        while (nedtelling >= 1)
        {
            Console.WriteLine(nedtelling);
            nedtelling--;
        }


        int tall = 5;
        int kvadrat = KvadrerTall(tall);
        Console.WriteLine($"Kvadratet av {tall} er {kvadrat}");

        Console.WriteLine("Partall mellom 1 og 10:");
        for (int i = 1; i <= 10; i++)
        {
            if (i % 2 == 0)
            {
                Console.WriteLine(i);
            }
        }

        int[] tallListe = { 3, 7, 2, 9 };
        int sum = 0;
        for (int i = 0; i < tallListe.Length; i++)
        {
            sum += tallListe[i];
        }
        Console.WriteLine("Summen av tallene i listen er: " + sum);
    }
    static int KvadrerTall(int tall)
    {
        return tall * tall;
    }
}