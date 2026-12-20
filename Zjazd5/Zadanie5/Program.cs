while (true)
{
    int[,] array = new int[4, 4];
    int max = 0, sum = 0, p = 0, np = 0;
    bool exit = false;

    Console.WriteLine("Wpisz 16 elementów tablicy, wpisanie znaku powoduje wyjście: ");
    for (int i = 0; i < 4; i++)
    {
        for (int j = 0; j < 4; j++)
        {
            if(int.TryParse(Console.ReadLine(),out array[i, j]))
            {
                sum += array[i, j];
                if (Convert.ToBoolean(array[i, j] % 2)) p += 1;
                else np += 1;
                if (max < array[i,j]) max = array[i,j];

            }
            else
            {
                Console.WriteLine("\nWprowadziłeś znak.");
                exit = true;
                break;
            }            
        }
        if (exit) { break;  }
    }
    if (exit) break;
    Console.WriteLine("Tablica");
    for(int i = 0; i < 4; i++)
    {
        for(int j = 0;j < 4; j++)
        {
            Console.Write(array[i, j] + " ");
        }
        Console.Write("\n");
    }
    Console.WriteLine("\nSumma wszystkich elementów wynosi: " + sum);
    sum = 0;
    for (int i = 0;i < 4; i++)
    {
        for(int j = 0;j < 4; j++)
        {
            sum += array[i, j];
        }
        Console.WriteLine("Summa wiersza: " + sum);
        sum = 0;
    }
    for (int i = 0; i < 4; i++)
    {
        for( int j = 0;j < 4; j++)
        {
            sum += array[j, i];
        }
        Console.WriteLine("\nSumma kolumn: " + sum);
        sum = 0;
    }
    Console.WriteLine($"\nNajwiększy element :{max}\nLiczby parzyste : {p}\nLiczby nieparzyste: {np}");

}
