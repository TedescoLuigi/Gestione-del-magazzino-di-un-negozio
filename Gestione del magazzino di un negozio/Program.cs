namespace Gestione_del_magazzino_di_un_negozio
{
    internal class Program
    {

        // Funzione per inserire i dati dei prodotti
        static void InserimentoProdotti(string[] nomi, int[] quantità, double[] prezzi)
        {
            for (int i = 0; i < nomi.Length; i++)
            {
                Console.Write($"Inserisci il nome del prodotto {i + 1}: ");
                nomi[i] = Console.ReadLine();

                Console.Write($"Inserisci la quantità di {nomi[i]}: ");
                quantità[i] = Convert.ToInt32(Console.ReadLine());

                Console.Write($"Inserisci il prezzo unitario di {nomi[i]}: ");
                prezzi[i] = Convert.ToDouble(Console.ReadLine());
            }
        }

        static float CalcolaValoreTotale(string[] nomi, int[] quantità, double[] prezzi)
        {
            float valoreTotale = 0;

            for (int i = 0; i < nomi.Length; i++)
            {
               valoreTotale += (float)(quantità[i] * prezzi[i]);
            }

            return valoreTotale;
        }

        static void StampaSoglia(string[] nomi, int[] quantità, double[] prezzi, int soglia)
        {
            Console.WriteLine("Prodotti con quantità inferiore alla soglia:");

            for (int i = 0; i < nomi.Length; i++)
            {
                if (quantità[i] < soglia)
                {
                    Console.WriteLine($"{nomi[i]}: Quantità = {quantità[i]}, Prezzo = {prezzi[i]}€");
                }
            }
        }

        static void Main(string[] args)
        {
            string[] nomi = new string[5];
            int[] quantità = new int[5];
            double[] prezzi = new double[5];

            InserimentoProdotti(nomi, quantità, prezzi);

            double valoreTotale = CalcolaValoreTotale(nomi, quantità, prezzi);
            Console.WriteLine($"Valore totale del magazzino: {valoreTotale}€");

            Console.Write("Inserisci la soglia di quantità: ");
            int soglia = Convert.ToInt32(Console.ReadLine());
            StampaSoglia(nomi, quantità, prezzi, soglia);
        }
    }
}
