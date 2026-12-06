

using System.Numerics;

void part1()
{
    string filePath = Path.GetFullPath(Path.Combine(
        AppContext.BaseDirectory,
        "..", "..", "..",
        "input.txt"));

    Part1 p1 = new  Part1();
    p1.Read(filePath);
    p1.Calculate();
    p1.Render();
    p1.WriteToFile(filePath+"-out");
    
}


part1();


class Part1
{
    SpatialMap map = new SpatialMap();
    Dictionary<int, List<int>> connections = new Dictionary<int, List<int>>();

    public void Read(string filePath)
    {
        foreach (var line in File.ReadAllLines(filePath))
        {
            string[] args = line.Split('-');
            int curr = int.Parse(args[0]);
            int[] children = args[1].Split(',').Select(x => int.Parse(x)).ToArray();
        
            if (!connections.ContainsKey(curr))
                connections.Add(curr, new List<int>());
        
            foreach (var child in children)
            {
                if (!connections[curr].Contains(child))
                    connections[curr].Add(child);
            
                if (!connections.ContainsKey(child))
                    connections.Add(child, new List<int>() {curr});
                else
                    connections[child].Add(curr);
            }
        }
    }


    void CalcFrame()
    {
        Dictionary<int, List<int>> cornerConnections = new Dictionary<int, List<int>>();
        Dictionary<int, List<int>> frameConnections = new Dictionary<int, List<int>>();
        
        foreach (var conn in connections)
        {
            if (conn.Value.Count == 4)
                continue;

            if (conn.Value.Count == 3)
            {
                frameConnections.Add(conn.Key, conn.Value);
                continue;
            }
            
            if (conn.Value.Count == 2)
                cornerConnections.Add(conn.Key, conn.Value);
        }

        foreach (var cornerConnectionsKey in cornerConnections.Keys)
            connections.Remove(cornerConnectionsKey);

        foreach (var frameConnectionsKey in frameConnections.Keys)
            connections.Remove(frameConnectionsKey);

        var startingPoint = cornerConnections.First();
        cornerConnections.Remove(startingPoint.Key);
        
        int rightNeighbor = startingPoint.Value[0];
        int upNeighbor = startingPoint.Value[1];

        map.Set(startingPoint.Key, (0, 0));
        map.Set(rightNeighbor, (1, 0));
        map.Set(upNeighbor, (0, 1));

        if (frameConnections.TryGetValue(rightNeighbor, out var rightFrameChildren))
        {
            CalcChildren(rightNeighbor, rightFrameChildren, 1, true);
        }
        else if (cornerConnections.Remove(rightNeighbor, out var rightCornerChildren))
        {
            CalcChildren(rightNeighbor, rightCornerChildren, 2, true);
        }

        if (frameConnections.TryGetValue(upNeighbor, out var upFrameChildren))
        {
            CalcChildren(upNeighbor, upFrameChildren, 2, false);
        }
        else if (cornerConnections.Remove(upNeighbor, out var upCornerChildren))
        {
            CalcChildren(upNeighbor, upCornerChildren, 1, false);
        }

        void CalcChildren(int parent, List<int> children, int dir, bool ccw)
        {
            map.TryGetPosition(parent, out var parentPos);

            foreach (var child in children)
            {
                if (map.TryGetPosition(child, out _))
                    continue;

                bool isFrame = frameConnections.TryGetValue(child, out var nextFrameChildren);
                List<int>? nextCornerChildren = null;
                bool isCorner = !isFrame && cornerConnections.Remove(child, out nextCornerChildren);

                if (!isFrame && !isCorner)
                    continue;

                if (dir == 1)
                    map.Set(child, (parentPos.x + 1, parentPos.y));
                else if (dir == 2)
                    map.Set(child, (parentPos.x, parentPos.y + 1));
                else if (dir == 3)
                    map.Set(child, (parentPos.x - 1, parentPos.y));
                else if (dir == 4)
                    map.Set(child, (parentPos.x, parentPos.y - 1));

                if (isCorner)
                {
                    int nextDir = ccw
                        ? (dir == 4 ? 1 : dir + 1)
                        : (dir == 1 ? 4 : dir - 1);
                    CalcChildren(child, nextCornerChildren!, nextDir, ccw);
                }
                else
                {
                    CalcChildren(child, nextFrameChildren!, dir, ccw);
                }
            }
        }
    }
    
    

    public void Calculate()
    {
        CalcFrame();
    }

    public void Print()
    {
        foreach (var connection in connections)
        {
            Console.WriteLine($"{connection.Key} - {string.Join(",", connection.Value)}");
        }
    }
    
    public void Render()
    {
        map.Render();
    }
    public void WriteToFile(string filePath)
    {
        map.WriteToFile(filePath);
    }
}


public class SpatialMap
{
    private readonly Dictionary<int, (int x, int y)> idToPos = new();
    private readonly Dictionary<(int x, int y), int> posToId = new();

    public void Set(int id, (int x, int y) pos)
    {
        if (idToPos.TryGetValue(id, out var oldPos))
            posToId.Remove(oldPos);

        idToPos[id] = pos;
        posToId[pos] = id;
    }

    public bool TryGetObjectAt((int x, int y) pos, out int id)
    {
        return posToId.TryGetValue(pos, out id);
    }

    public bool TryGetPosition(int id, out (int x, int y) pos)
    {
        return idToPos.TryGetValue(id, out pos);
    }

    public void Render()
    {
        if (posToId.Count == 0)
            return;

        int minX = posToId.Keys.Min(p => p.x);
        int maxX = posToId.Keys.Max(p => p.x);
        int minY = posToId.Keys.Min(p => p.y);
        int maxY = posToId.Keys.Max(p => p.y);

        int width = posToId.Values.Max(id => id.ToString().Length) + 1;

        for (int y = maxY; y >= minY; y--)
        {
            for (int x = minX; x <= maxX; x++)
            {
                if (posToId.TryGetValue((x, y), out int id))
                    Console.Write(id.ToString().PadLeft(width));
                else
                    Console.Write(".".PadLeft(width));
            }
            Console.WriteLine();
        }
    }
    
    public void WriteToFile(string filePath)
    {
        if (posToId.Count == 0)
            return;

        int minX = posToId.Keys.Min(p => p.x);
        int maxX = posToId.Keys.Max(p => p.x);
        int minY = posToId.Keys.Min(p => p.y);
        int maxY = posToId.Keys.Max(p => p.y);

        int width = posToId.Values.Max(id => id.ToString().Length) + 1;

        using var writer = new StreamWriter(filePath);
        for (int y = maxY; y >= minY; y--)
        {
            for (int x = minX; x <= maxX; x++)
            {
                if (posToId.TryGetValue((x, y), out int id))
                    writer.Write(id.ToString().PadLeft(width));
                else
                    writer.Write(".".PadLeft(width));
            }
            writer.WriteLine();
        }
    }
}