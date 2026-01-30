using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Scegli il livello:\n1 - Facile (1-5)\n2 - Medio (1-10)\n3 - Difficile (1-20)");
        int livello = int.Parse(Console.ReadLine());

        // Usiamo un calcolo o uno switch per il range
        int maxNumero = livello == 1 ? 5 : (livello == 2 ? 10 : 20);
        int numeroSegreto = new Random().Next(1, maxNumero + 1);

        int tentativiMassimi = 3;
        bool vinto = false;

        for (int i = 1; i <= tentativiMassimi; i++)
        {
            Console.Write($"\nTentativo {i} - Indovina il numero: ");
            int tentativo = int.Parse(Console.ReadLine());

            if (tentativo == numeroSegreto)
            {
                Console.WriteLine("NUMERO ESATTO! Hai vinto!");
                vinto = true;
                break; // Esci dal ciclo se hai vinto
            }

            // Se non è l'ultimo tentativo, dai un suggerimento
            if (i < tentativiMassimi)
            {
                string suggerimento = tentativo > numeroSegreto ? "ALTO" : "BASSO";
                Console.WriteLine($"NUMERO TROPPO {suggerimento}, HAI ANCORA {tentativiMassimi - i} TENTATIVI");
            }
        }

        if (!vinto)
        {
            Console.WriteLine($"\nGAME OVER. Il numero era: {numeroSegreto}");
        }
    }
}
