// See https://aka.ms/new-console-template for more information


using Flights_Console;

Console.WriteLine("4.feladat");
Console.WriteLine(Solution.FilesRead());

if(Solution.Flights == null || Solution.Airlines == null)
    return;
Console.WriteLine();

float inputNum = GetInput();
foreach(var f in Solution.GetByInput(inputNum)!)
{
    Console.WriteLine($"\t{f.destination} - {f.flight_duration} ({f.date})");
}

Console.WriteLine("\n8.feladat: A maximális eltelt napok száma két légitársaság útjai között:");
foreach (var item in Solution.GetStat())
{
    Console.WriteLine($"\t{item.Key}: {item.Value} óra");
}

float GetInput()
{
	bool isOk = true;
	float inputNum;
	string? input = "";
	do
	{
		if(!isOk)
            Console.WriteLine("\tHibás érték! Kérjük adjon meg 0-nál nagyobb számot!");
        Console.Write("6.feladat: Kérem adja meg a maximális időt órában: ");
		input = Console.ReadLine()?.Replace(".", ",");
		isOk = false;
	} while (!float.TryParse(input, out inputNum) || inputNum <= 0);
	return inputNum;
}


