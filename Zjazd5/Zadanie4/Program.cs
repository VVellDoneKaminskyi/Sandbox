while (true)
{
    bool exit = false;
    const int l = 12;
    int[,] array = new int[l,2];
    int[] tablica = new int[l];
    int temp = 0, unic = 0;
    Console.WriteLine("\nWpisz 12 liczb całkowitych, znak spowoduje wyjście z programu.");
    for (int i = 0; i < l; i++)
    {
        if (int.TryParse(Console.ReadLine(), out tablica[i]))
        {
            if (i == 0)
            {
                array[i,0] = tablica[i];
                array[i, 1] = 1;
                continue;
            }
            for(int j = 0; j < i; j++)
            {
                if (tablica[i] == tablica[j])
                {
                    array[j, 1] += 1;
                    break;
                } else if ((i - 1) == j )
                {
                    array[i, 0] = tablica[i];
                    array[i, 1] = 1;
                }
            }
           
        } 
        else
        {
            exit = true;
            break;
        }
    }
    if (exit) break;
    Console.WriteLine("\nPowtarzające się liczby :");
    for(int i = 0; i < l; i++)
    {
        if (array[i,1] > 1)
        {
            Console.Write(tablica[i] + " ");
        }
    }
    for (int i = 0; i < l; i++)
    {
        if (array[i, 1] > 1)
        {
            Console.WriteLine($"\nLiczba {array[i, 0]} powtarza się {array[i, 1]} razy");
        }
    }
    Console.Write("\nLiczby które nie powtarzają sie: ");
    int[] unicNumbers = new int[l];
    for (int i = 0;i < l; i++)
    {
        if (array[i,1] == 1)
        {
           
            unicNumbers[temp] = array[i,0];
            Console.Write(unicNumbers[temp] +" ");
            temp++;
        }
    }
}