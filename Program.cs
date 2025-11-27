using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Course2lab8Copy
{
    internal class main
    {
        public static void Main()
        {
            int[,] G;
            int numG, current;
            int[] visited;
            Random rand = new Random();

            Console.WriteLine("Введите количество вершин в графе: ");
            numG = Convert.ToInt32(Console.ReadLine());

            visited = new int[numG];
            G = new int[numG, numG];

            for (int i = 0; i < numG; i++)
            {
                visited[i] = 0;
                for (int j = i; j < numG; j++)
                {
                    G[i, j] = G[j, i] = (i == j ? 0 : rand.Next(0, 2));
                }
            }

            Console.WriteLine("\nСгенерированная матрица:");
            for (int i = 0; i < numG; i++)
            {
                for (int j = 0; j < numG; j++)
                {
                    Console.Write(G[i, j] + " ");
                }
                Console.WriteLine();
            }
            Console.WriteLine("Введите вершину, с которой начать обход в ширину: ");
            current = Convert.ToInt32(Console.ReadLine());

            BFSWithStandardQueue(G, numG, visited, current);
        }

        public static void BFSWithStandardQueue(int[,] G, int numG, int[] visited, int s)
        {
            Queue<int> q = new Queue<int>();
            visited[s] = 1;
            q.Enqueue(s);

            while (q.Count != 0)
            {
                int v = q.Dequeue();
                Console.Write(v + " ");

                for (int i = 0; i < numG; i++)
                {
                    if (G[v, i] == 1 && visited[i] == 0)
                    {
                        q.Enqueue(i);
                        visited[i] = 1;
                    }
                }
            }
            Console.WriteLine();
        }
    }
}