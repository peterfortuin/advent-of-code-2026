using System.Collections.ObjectModel;

namespace advent_of_code_2026;

public class Day02: PuzzleBase
{
    public override List<string> GetExampleInputOfPuzzle1()
    {
        return ["obbvb"];
    }

    public override List<string> GetExampleInputOfPuzzle2()
    {
        return ["vrvbvg"];
    }

    public override string GetExampleOutPutOfPuzzle1()
    {
        return "16";
    }

    public override string GetExampleOutPutOfPuzzle2()
    {
        return "33";
    }

    public override List<string> GetTestingInput()
    {
        return ReadLines("Day02");
    }

    public override string RunPuzzle1(ReadOnlyCollection<string> lines)
    {
        var waypointOrder = "roygbv";

        var waypoints = waypointOrder[1..];
        var program = lines[0];
        var travelDistance = 0;

        while (program.Length > 0)
        {
            if (!waypoints.Contains(program[0]))
                waypoints += waypointOrder;
            
            var distance = waypoints.IndexOf(program[0]) + 1;
            travelDistance = travelDistance + distance;
            waypoints = waypoints.Substring(distance);

            program = program.Remove(0, 1);
        }
        
        return travelDistance.ToString();
    }

    public override string RunPuzzle2(ReadOnlyCollection<string> lines)
    {
        var waypointOrder = "roygbv";
        
        var waypoints = waypointOrder[1..];
        var program = lines[0];
        var travelDistance = 0;

        while (program.Length > 0)
        {
            if (waypoints.Length < 6)
                waypoints += waypointOrder;
            
            var distance = program.Distinct().Select(uniqueProgramValue => waypoints.IndexOf(uniqueProgramValue)).ToList().Max() + 1;
            var letterToRemove = waypoints[distance - 1];
            
            travelDistance += distance;
            waypoints = waypoints.Substring(distance);

            program = program.Remove(program.IndexOf(letterToRemove), 1);
        }
        
        return travelDistance.ToString();
    }
}