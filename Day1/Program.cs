
void Part1()
{
    Dictionary<int, int> items = new Dictionary<int, int>();
    string filePath = Path.GetFullPath(Path.Combine(
        AppContext.BaseDirectory,
        "..", "..", "..",
        "input.txt"));

    foreach (string line in File.ReadLines(Path.GetFullPath(filePath)))
    {
        if (items.ContainsKey(int.Parse(line)))
        {
            items[int.Parse(line)]++;
        }
        else
        {
            items.Add(int.Parse(line), 1);
        }
    }


    List<int> topItems = new List<int>();

    foreach (var item in items)
    {
        if (topItems.Count < 3)
        {
            topItems.Add(item.Key);
            continue;
        }

        int smallest = topItems[0];

        foreach (var topItem in topItems.GetRange(1,2))
        {
            if (items[topItem] < items[smallest])
            {
                smallest = topItem;
            }
        }

        if (items[smallest] < item.Value)
        {
            topItems.Remove(smallest);
            topItems.Add(item.Key);
        }
    }


    int score = 1;
    foreach (var i in topItems)
    {
        score *= i;
    }
    Console.WriteLine(score);

}





void Part2()
{
    Dictionary<int, int> items = new Dictionary<int, int>();
    string filePath = Path.GetFullPath(Path.Combine(
        AppContext.BaseDirectory,
        "..", "..", "..",
        "input.txt"));

    foreach (string line in File.ReadLines(Path.GetFullPath(filePath)))
    {
        if (items.ContainsKey(int.Parse(line)))
        {
            items[int.Parse(line)]++;
        }
        else
        {
            items.Add(int.Parse(line), 1);
        }
    }


    List<int> topItems = new List<int>();

    foreach (var item in items)
    {
        if (topItems.Count < 3)
        {
            topItems.Add(item.Key);
            continue;
        }

        int largest = topItems[0];

        foreach (var topItem in topItems.GetRange(1,2))
        {
            if (items[topItem] > items[largest])
            {
                largest = topItem;
            }
        }

        if (items[largest] > item.Value)
        {
            topItems.Remove(largest);
            topItems.Add(item.Key);
        }
    }


    int score = 1;
    foreach (var i in topItems)
    {
        score *= i;
    }
    Console.WriteLine(score);

}

Part1();
Part2();