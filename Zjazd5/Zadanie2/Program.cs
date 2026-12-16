using System.ComponentModel.Design;

do {
    int[] array = new int[8];
    int temp = 0;
    bool exit = false;
    Console.WriteLine("\nWpisz liczbę: ");
    for (int i = 0;i < 8; i++)
    {
        if (int.TryParse(Console.ReadLine(), out array[i])) ;
        else {
            exit = true;
            break;
            
        }       
    }
    if (exit) break;
    Console.WriteLine("\nWszystkie elementy :");
    for(int i = 0; i < 8; i++)
    {
        Console.Write(array[i] + " ");
    }
    Console.WriteLine("\nTablica po przesunieńciu: ");
    for(int i = (array.Length - 1); i>= 0; i--)
    {
        if (i == array.Length - 1)
        {
            temp = array[i];
            array[i] = array[i-1];
        }
        else if (i == 0) array[i] = temp;
        else
        {
            array[i] = array[i - 1];
            
        }

    }
    for(int i = 0; i < array.Length ; i++) Console.Write(array[i]+" ");
} while (true);
