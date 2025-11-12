string[] inputNums = Console.ReadLine().Split(' ');

string[] findedText = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);

string[] newspaperText = Console.ReadLine().Split(' ',StringSplitOptions.RemoveEmptyEntries);

string output = "GOOD NOTE";
for (int i = 0; i < findedText.Length; i++)
{
    bool good = false;
    for(int j = 0; j < newspaperText.Length; j++)
    {
        if (findedText[i] == newspaperText[j])
        {
            good = true;
            newspaperText[j] = " ";
            break;
        }
    }
    if (good == false) output = findedText[i];
}

Console.WriteLine(output);


