string[] inputNums = Console.ReadLine().Split(' ');

int[] peopleFromOkrug = new int[Convert.ToInt32(inputNums[0])];

int allPriceForBuy = 0;

for(int i = 0; i < peopleFromOkrug.Length; i++)
{
    peopleFromOkrug[i] = Convert.ToInt32(Console.ReadLine());
}

Array.Sort(peopleFromOkrug);

for (int i = 0; i < peopleFromOkrug.Length; i++)
{
    allPriceForBuy += (peopleFromOkrug[i] / 2 + 1) * Convert.ToInt32(inputNums[1]);
}

Console.WriteLine(allPriceForBuy);
