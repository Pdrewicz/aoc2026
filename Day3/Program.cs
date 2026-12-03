using System.Data;

List<string> map;

int checkSquare(int row, int col)
{
    int count = 0;
    for (int i = 1; i <  map[row].Length - col && row+i < map.Count; i++)
    {
        if (map[row][col+i] == '#' && map[row+i][col] == '#'
            && map[row+i][col+i] == '#')
        {
            count++;
        }
    }

    return count;
}

void part1()
{
    string filePath = Path.GetFullPath(Path.Combine(
        AppContext.BaseDirectory,
        "..", "..", "..",
        "input.txt"));
    
    map = File.ReadAllLines(filePath).ToList();

    int squares = 0;

    for (int row = 0; row <  map.Count; row++)
    {
        for (int col = 0; col < map[row].Length; col++)
        {
            if (map[row][col] == '#')
                squares += checkSquare(row, col);
        }
    }
    
    Console.WriteLine(squares);
}



int checkSquare2(int row, int col)
{
    int count = 0;
    for (int i = 1; col+ i <  map[row].Length && row+i < map.Count; i++)
    {
        for (int j = 0; row + i + j < map.Count && col - j >= 0; j++)
        {
            if (map[row + j][col + i] == '#' && map[row + i][col - j] == '#'
                                             && map[row + j +i][col +i -j] == '#')
            {
                count++;
            }
        }
    }

    return count;
}


void part2()
{
    string filePath = Path.GetFullPath(Path.Combine(
        AppContext.BaseDirectory,
        "..", "..", "..",
        "input.txt"));
    
    map = File.ReadAllLines(filePath).ToList();

    int squares = 0;

    for (int row = 0; row <  map.Count; row++)
    {
        for (int col = 0; col < map[row].Length; col++)
        {
            if (map[row][col] == '#')
                squares += checkSquare2(row, col);
        }
    }
    
    Console.WriteLine(squares);
}

part2();