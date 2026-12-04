using System.Data;
using System.Text;

void part1()
{
  string filePath = Path.GetFullPath(Path.Combine(
    AppContext.BaseDirectory,
    "..", "..", "..",
    "input.txt"));
    
  var lines = File.ReadAllLines(filePath).Where(l => !string.IsNullOrEmpty(l)).ToList();
  int answer = 0;
  
  foreach (string line in lines)
  {
    Day4 day4 = new Day4();

    day4.init(line);
    answer += day4.sequence.Length;
  }
  
  Console.WriteLine(answer);
}


void part2()
{
  string filePath = Path.GetFullPath(Path.Combine(
    AppContext.BaseDirectory,
    "..", "..", "..",
    "input.txt"));
  
  string line = string.Join("", File.ReadAllLines(filePath).Where(l => !string.IsNullOrEmpty(l)));
  
  Day4 day4 = new Day4();

  day4.init(line);
  
  Console.WriteLine(day4.sequence);
  Console.WriteLine(day4.sequence.Length);
}


part2();







public class Day4 {
    string line;
    public string sequence = "";

    int check(string _seq) {
        string tempSequence = _seq;
        for (int i = 0; i < line.Length; i++) {
            if (line[i] != tempSequence[i % tempSequence.Length] && line[i] != '?')
            {
              if (tempSequence[i % tempSequence.Length] == '?')
              {
                var sb = new StringBuilder(tempSequence);
                sb[i % tempSequence.Length] = line[i];
                tempSequence = sb.ToString();
              } else
                  return i;
            }
        }
        return -1;
    }

    bool calc() {
      string mainTempSequence = "";

      for (int j = 0; j < line.Length; j++)
      {
        mainTempSequence += line[j];
        if (check(mainTempSequence) == -1)
        {
          sequence = mainTempSequence;
          return true;
        }
      }
      
      return false;
    }

    
    public void init(string _l) {
        line = _l;

        if (calc()) {
          Console.WriteLine("Hard");
          Console.WriteLine(sequence);
          return;
        }
    }
}