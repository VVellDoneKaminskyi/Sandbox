using System.ComponentModel.Design;

do
{
    bool ex = false;
    int[] array = new int[10];
    int max = 0, sum = 0, min = 0, index = 0;
    float srednia;
    Console.WriteLine("\nWpisz 10 liczb");
    for (int i = 0; i < 10; i++)
    {
        if (int.TryParse(Console.ReadLine(), out array[i]))
        {
            if (i == 0) min = array[i];
            else if (array[i] < min) min = array[i];
            if (array[i] > max)
            {
                max = array[i];
                index = i;
            }
            sum += array[i];

        }
        else
        {
            ex = true;
            break;
        }
    }
    if (ex) break;
    for (int i = 0; i < 10; i++) Console.Write(array[i] + " ");
    Console.WriteLine($"\nSumma wszystkich elementów: {sum}\nŚrednia: {Convert.ToDecimal(Convert.ToDecimal(sum)/10)}\nNajwiększa liczba: {max}\nNajmniejsza liczba: {min}\nIndex największego: {index}\nLiczby większe od średniej: \n");
    for (int i = 0;i < 10; i++)
    {
        if (array[i] > Convert.ToDecimal(Convert.ToDecimal(sum) / 10)) Console.Write(array[i] + " ");
    }
} while (true);
