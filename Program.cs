int count = Convert.ToInt32(Console.ReadLine());

string[] input = new string[count];

for(int i = 0; i < count; i++)
{
    input[i] = Console.ReadLine().ToLower();
}

string[] output = new string[count];

for (int i = 0; i < count; i++)
{
    if (input[i].Length == 1)
    {
        output[i] = "YES";
    }
    else
    {
        int leftStart = 0;
        int rightStart = input[i].Length - 1;
        while (leftStart != input[i].Length / 2 && rightStart != input[i].Length / 2)
        {
            if (input[i][leftStart] != input[i][rightStart])
            {
                output[i] = "NO";
                break;
            }
            output[i] = "YES";
            leftStart++;
            rightStart--;
        }
    }
    Console.WriteLine(output[i]);
}

