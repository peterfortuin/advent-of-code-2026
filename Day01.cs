using System.Collections.ObjectModel;
using System.Text.RegularExpressions;

namespace advent_of_code_2026;

class Day01 : PuzzleBase
{
    public override List<string> GetExampleInputOfPuzzle1()
    {
        return
        [
            .. """
               57
               57
               55
               57
               76
               78
               57
               45
               43
               78
               43
               76
               43
               78
               57
               45
               57
               76
               43
               43
               76
               """.Split("\n")
        ];
    }

    public override List<string> GetExampleInputOfPuzzle2()
    {
        return GetExampleInputOfPuzzle1();
    }

    public override string GetExampleOutPutOfPuzzle1()
    {
        return "186276";
    }

    public override string GetExampleOutPutOfPuzzle2()
    {
        return "193050";
    }

    public override List<string> GetTestingInput()
    {
        return ReadLines("Day01");
    }

    public override string RunPuzzle1(ReadOnlyCollection<string> lines)
    {
        var numbers = lines
            .Select(int.Parse)
            .GroupBy(x => x)
            .ToDictionary(item => item.Key, item => item.Count())
            .OrderByDescending(x => x.Value)
            .ToDictionary(k => k.Key, v => v.Value);
        
        var answer = numbers.Keys.ToList()[0] * numbers.Keys.ToList()[1] * numbers.Keys.ToList()[2];
        
        return answer.ToString();
    }

    public override string RunPuzzle2(ReadOnlyCollection<string> lines)
    {
        var numbers = lines
            .Select(int.Parse)
            .GroupBy(x => x)
            .ToDictionary(item => item.Key, item => item.Count())
            .OrderByDescending(x => x.Value)
            .ToDictionary(k => k.Key, v => v.Value);

        var numberOfAnswers = numbers.Count;
        var answer = numbers.Keys.ToList()[numberOfAnswers - 1] * numbers.Keys.ToList()[numberOfAnswers - 2] * numbers.Keys.ToList()[numberOfAnswers - 3];
        
        return answer.ToString();
    }
}