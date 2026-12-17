while (true)
{
    bool exit = false;
    int[] array = new int[10];
    int temp;
    Console.WriteLine("\nWpisz elementy tablicy :");
    for (int i = 0; i < array.Length; i++)
    {
        if (int.TryParse(Console.ReadLine(), out array[i])) ;
        else
        {
            exit = true;
            break;
        }
    }
    if (exit) break;
    Console.WriteLine("\nTablica bez zmian: ");
    for (int i = 0; i < array.Length ; i++) {
        Console.Write(array[i] + " ");
    }
    for (int i = 0; i < array.Length; i++) {
        for (int j = 0; j < array.Length; j++) {
            if (array[i] < array[j])
            {
                temp = array[i];
                array[i] = array[j];
                array[j] = temp;
            }
        }
    }
    Console.WriteLine("\nTablica sortowana rosnąco: ");
    for (int i = 0; i < array.Length; i++)
    {
        Console.Write(array[i] + " ");
    }

    for (int i = 0; i < array.Length; i++)
    {
        for (int j = 0; j < array.Length; j++)
        {
            if (array[i] > array[j])
            {
                temp = array[i];
                array[i] = array[j];
                array[j] = temp;
            }
        }
    }
    Console.WriteLine("\nTablica sortowana malejąco: ");
    for (int i = 0; i < array.Length; i++)
    {
        Console.Write(array[i] + " ");
    }

}
