
using System.Collections.ObjectModel;

void part1()
{
    string filePath = Path.GetFullPath(Path.Combine(
        AppContext.BaseDirectory,
        "..", "..", "..",
        "input.txt"));


    List<string> buttons = new List<string>();
    Microwave microwave = new Microwave();

    foreach (var line in File.ReadAllLines(filePath))
    {
        buttons.AddRange(line.Split(' '));
    }
    
  
    microwave.tryAll(buttons);
}


void part2()
{
    string filePath = Path.GetFullPath(Path.Combine(
        AppContext.BaseDirectory,
        "..", "..", "..",
        "input.txt"));


    List<string> buttons = new List<string>();
    Microwave2 microwave = new Microwave2();

    foreach (var line in File.ReadAllLines(filePath))
    {
        buttons.AddRange(line.Split(' '));
    }
    
  
    microwave.tryAll(buttons);
}

part2();


class Microwave()
{
    public List<int> possible = new List<int>();
    
    int add(int num, int a)
    {
        if (num == 0)
            return a;
        else
            return int.Parse(num.ToString() + a);
    }

    int mult(int num, int a)
    {
        return num * a;
    }
    
    int div(int num, int a)
    {
        return num / a;
    }
    
    int repl(int num, int a, int b)
    {
        string str = num.ToString();
        str = str.Replace(a.ToString(),b.ToString());
        return int.Parse(str);
    }
    
    int oct(int num)
    {
        return int.Parse(Convert.ToString(num, 8));
    }
    
    int bksp(int num)
    {
        string str = num.ToString().Substring(0, num.ToString().Length - 1);
        if (str == "") str = "0";
        return int.Parse(str);
    }

    void tryAllNext(int num, List<string> buttons, int depth)
    {
        if (depth >= 3) return;

        foreach (var button in buttons)
        {
            string cleanButton = button.Substring(1, button.Length - 2);
            int next;

            if (cleanButton.Contains("->"))
            {
                var nums = cleanButton.Split("->");
                next = repl(num, int.Parse(nums[0]), int.Parse(nums[1]));
            }
            else if (Char.IsDigit(cleanButton[0]))
                next = add(num, int.Parse(cleanButton));
            else if (cleanButton[0] == '*')
                next = mult(num, int.Parse(cleanButton.Substring(1)));
            else if (cleanButton[0] == '/')
                next = div(num, int.Parse(cleanButton.Substring(1)));
            else if (cleanButton == "oct")
                next = oct(num);
            else if (cleanButton == "bksp")
                next = bksp(num);
            else continue;

            possible.Add(next);
            tryAllNext(next, buttons, depth + 1);
        }
    }

    public void tryAll(List<string> buttons)
    {
        possible.Add(0);
        tryAllNext(0, buttons, 0);

        int sum = 0;
        foreach (var i in possible.Distinct().OrderBy(x => x))
        {
            Console.WriteLine(i);
            sum += i;
        }
        Console.WriteLine("-----");
        Console.WriteLine(sum);
    }
}


class Microwave2()
{
    public List<int> possible = new List<int>();
    
    int add(int num, int a)
    {
        if (num == 0)
            return a;
        else
            return int.Parse(num.ToString() + a);
    }

    int mult(int num, int a)
    {
        return num * a;
    }
    
    int div(int num, int a)
    {
        return num / a;
    }
    
    int repl(int num, int a, int b)
    {
        string str = num.ToString();
        str = str.Replace(a.ToString(),b.ToString());
        return int.Parse(str);
    }
    
    int oct(int num)
    {
        return int.Parse(Convert.ToString(num, 8));
    }
    
    int bksp(int num)
    {
        string str = num.ToString().Substring(0, num.ToString().Length - 1);
        if (str == "") str = "0";
        return int.Parse(str);
    }
    
    void tryAllNext(int num, List<string> buttons, int depth)
    {
        // if (depth >= 3) return;

        foreach (var button in buttons)
        {
            string cleanButton = button.Substring(1, button.Length - 2);
            int next;

            if (cleanButton.Contains("->"))
            {
                var nums = cleanButton.Split("->");
                next = repl(num, int.Parse(nums[0]), int.Parse(nums[1]));
            }
            else if (Char.IsDigit(cleanButton[0]))
                next = add(num, int.Parse(cleanButton));
            else if (cleanButton[0] == '*')
                next = mult(num, int.Parse(cleanButton.Substring(1)));
            else if (cleanButton[0] == '/')
                next = div(num, int.Parse(cleanButton.Substring(1)));
            else if (cleanButton == "oct")
                next = oct(num);
            else if (cleanButton == "bksp")
                next = bksp(num);
            else continue;

            if (next > 9999 || possible.Contains(next))
                continue;
            
            possible.Add(next);
            tryAllNext(next, buttons, depth + 1);
        }
    }

    public void tryAll(List<string> buttons)
    {
        possible.Add(0);
        tryAllNext(0, buttons, 0);

        int sum = 0;
        foreach (var i in possible.Distinct().OrderBy(x => x))
        {
            Console.WriteLine(i);
            sum += i;
        }
        Console.WriteLine("-----");
        Console.WriteLine(sum);
    }
}
