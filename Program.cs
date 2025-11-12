using System;

namespace DesafioProgram
{
    class Program
    {
        static void Main()
        {
            string[] nomes = { "Paulo", "Lurdes", "Ana", "Cris", "Gisele", "Du", "Elizeo", "Erli", "Luyze", "Lays" };
            string pesquisa = "Luyze";
            bool achou = false;

            for (int i = 0; i < nomes.Length; i++)
            {
                if (nomes[i] == pesquisa)
                {
                    Console.WriteLine($"Nome {pesquisa} encontrado na posição {i}.");
                    achou = true;
                    break;
                }
            }

            if (!achou)
            {
                Console.WriteLine("Nome não encontrado.");
            }
        }
    }
}