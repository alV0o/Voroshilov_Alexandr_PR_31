int n = Convert.ToInt32(Console.ReadLine());
string[] diametresInString = Console.ReadLine().Split(' ');

int[] diametres = new int[n*2];

for (int i = 0; i < n*2; i++)
{
    diametres[i] = Convert.ToInt32(diametresInString[i]);
}

Array.Sort(diametres);
Array.Reverse(diametres);

bool firstNum = true;
for (int i = 0; i < n*2; i++)
{
    for (int j = 0; j < n * 2; j++)
    {
        if (diametres[i] == Convert.ToInt32(diametresInString[j]))
        {
            Console.Write((j + 1) + " ");
            break;
        }
    }
    if (firstNum)
    {
        firstNum = false;
    }
    else
    {
        firstNum = true;
        Console.WriteLine();
    }
}