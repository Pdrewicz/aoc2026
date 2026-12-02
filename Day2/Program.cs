
using System.Collections;

void part1()
{
    string filePath = Path.GetFullPath(Path.Combine(
        AppContext.BaseDirectory,
        "..", "..", "..",
        "input.txt"));
    
    string path = File.ReadAllText(Path.GetFullPath(filePath));

    
    Dictionary<char, int> waypoints = new Dictionary<char, int>();
    waypoints.Add('r', 0);
    waypoints.Add('o', 1);
    waypoints.Add('y', 2);
    waypoints.Add('g', 3);
    waypoints.Add('b', 4);
    waypoints.Add('v', 5);

    int distance = 0;
    
    foreach (var c in path)
    {
        int toTravel = waypoints[c] - (distance % 6);
        if (toTravel <= 0)
            toTravel += 6;
        
        distance += toTravel;
    }
    
    Console.WriteLine(distance);
}



void part2()
{
    string filePath = Path.GetFullPath(Path.Combine(
        AppContext.BaseDirectory,
        "..", "..", "..",
        "input.txt"));
    
    string str = File.ReadAllText(Path.GetFullPath(filePath));

    
    List<char> waypoints = new List<char>();
    waypoints.Add('r');
    waypoints.Add('o');
    waypoints.Add('y');
    waypoints.Add('g');
    waypoints.Add('b');
    waypoints.Add('v');

    int distance = 0;

    List<char> oldPath = new List<char>();
    List<char> newPath = new List<char>();
    
    foreach (var c in str)
    {
        oldPath.Add(c);
    }

    while (oldPath.Count > 0)
    {
        char c;
        if (newPath.Count == 0)
        {
            c = 'r';
        } else
            c = newPath.Last();
        
        int i = waypoints.IndexOf(c);

        while (!oldPath.Contains(waypoints[i]))
        {
            i--;
            if (i < 0)
                i = 5;
        }
        
        newPath.Add(waypoints[i]);
        oldPath.Remove(waypoints[i]);
    }
    
    foreach (var c in newPath)
    {
        Console.Write(c);
        
        int toTravel = waypoints.IndexOf(c) - (distance % 6);
        if (toTravel <= 0)
            toTravel += 6;
        
        distance += toTravel;
    }
    Console.WriteLine("\n"+distance);
}

part2();