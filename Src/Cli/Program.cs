using System.Data.SqlTypes;
using System.Diagnostics;

Console.WriteLine("Choose a day of the month from 1-24 (obvs. not beyond today. OBVS!!)");
string? chosenDay = Console.ReadLine();

var sw = Stopwatch.StartNew();

switch (chosenDay)
{
	case "1":
        List<int> ids = [.. File.ReadLines("day1.txt").Select(row => int.Parse(row))];

        var orderedGroupedIds = ids.GroupBy<int, int>(id => id)
        .Select(id => new KeyValuePair<int, int>(id.Key, id.Count()))
        .OrderByDescending(group => group.Value)
        .ToList();

        // part 1
        sw.Stop();
        Console.WriteLine($"Elapsed: {sw.ElapsedMilliseconds} ms");
        Console.WriteLine("1.1: Most frequently occurring multiplied: {0}", orderedGroupedIds[2].Key * orderedGroupedIds[1].Key * orderedGroupedIds[0].Key);

        // part 2
        sw.Restart();

        orderedGroupedIds.Reverse();

        sw.Stop();
        Console.WriteLine($"Elapsed: {sw.ElapsedMilliseconds} ms");
        Console.WriteLine("1.2: Least frequently occurring multiplied: {0}", orderedGroupedIds[2].Key * orderedGroupedIds[1].Key * orderedGroupedIds[0].Key);

        break;

    case "2":

        // part 1
        List<char> repeatedWaypoints = [.. "roygbv"];

        List<char> routeWaypoints = [.. File.ReadAllText("day2.txt")];

        int previousPosition = 0;
        int totalDistancePart1 = 0;

        foreach (char routeWaypoint in routeWaypoints)
        {
            int newPosition = repeatedWaypoints.IndexOf(routeWaypoint);

            if (newPosition == previousPosition)
            {
                totalDistancePart1 += repeatedWaypoints.Count;
            }
            else if (newPosition > previousPosition) {
                totalDistancePart1 += (newPosition - previousPosition);
            }
            else
            {
                totalDistancePart1 += (repeatedWaypoints.Count - (previousPosition - newPosition));
            }

            previousPosition = newPosition;
        }

        sw.Stop();
        Console.WriteLine($"Elapsed: {sw.ElapsedMilliseconds} ms");
        Console.WriteLine("2.1: Distance travelled: {0}", totalDistancePart1);

        // part 2
        sw.Restart();

        int totalDistancePart2 = 0;

        for (int i = 0; i < repeatedWaypoints.Count; i++)
        {
            totalDistancePart2 += ((routeWaypoints.Count(w => w == repeatedWaypoints[i])) * 6) - 1;
        }

        sw.Stop();        
        Console.WriteLine($"Elapsed: {sw.ElapsedMilliseconds} ms");
        Console.WriteLine("2.2: Distance travelled: {0}", totalDistancePart2 + 1);

        break;

    case "3":
        // part 1
        string[] lines = await File.ReadAllLinesAsync("day3.txt");
        int maxYLength = lines.Length;
        int maxXLength = lines[0].Length;

        List<Tuple<int, int>> map = [];
        int currentLineNumber = 1;

        foreach (string line in lines)
        {
            int currentCharNumber = 1;

            foreach (char point in line)
            {
                if (point == '#')
                {
                    map.Add(Tuple.Create<int, int>(currentCharNumber, currentLineNumber));
                }                

                currentCharNumber++;
            }

            currentLineNumber++;
        }

        int squareCount = 0;

        foreach (var coordinate in map)
        {
            int squareSideLength = 1;

            while (coordinate.Item1 + squareSideLength <= maxXLength && coordinate.Item2 + squareSideLength <= maxYLength)
            {
                Tuple<int, int> upperRight = Tuple.Create(coordinate.Item1 + squareSideLength, coordinate.Item2);
                Tuple<int, int> lowerRight = Tuple.Create(upperRight.Item1, upperRight.Item2 + squareSideLength);
                Tuple<int, int> lowerLeft = Tuple.Create(lowerRight.Item1 - squareSideLength, lowerRight.Item2);

                if (map.Contains(upperRight) && map.Contains(lowerLeft) && map.Contains(lowerRight))
                {
                    squareCount++;
                }

                squareSideLength++;
            }
        }

        sw.Stop();
        Console.WriteLine($"Elapsed: {sw.ElapsedMilliseconds} ms");        
        Console.WriteLine("3.1: Found {0} squares", squareCount);

        // part 2
        sw.Restart();

        foreach (var cornerA in map)
        {
            foreach (var cornerB in map)
            {
                if (cornerB.Item1 > cornerA.Item1 && cornerB.Item2 > cornerA.Item2)
                {
                    var vector = Tuple.Create<int, int>(cornerB.Item1 - cornerA.Item1, cornerB.Item2 - cornerA.Item2);
                    var rotatedVector = Tuple.Create<int, int>(vector.Item2, -vector.Item1);

                    var cornerC = Tuple.Create<int, int>(cornerB.Item1 + rotatedVector.Item1, cornerB.Item2 + rotatedVector.Item2);
                    var cornerD = Tuple.Create<int, int>(cornerA.Item1 + rotatedVector.Item1, cornerA.Item2 + rotatedVector.Item2);

                    if (map.Contains(cornerC) && map.Contains(cornerD))
                    {
                        squareCount++;
                    }
                }
            }
        }

        sw.Stop();
        Console.WriteLine($"Elapsed: {sw.ElapsedMilliseconds} ms");
        Console.WriteLine("3.2: Found {0} squares", squareCount);

        break;

    case "4":

        // erm


        break;



    default:
        throw new ArgumentException("You were warned ...");
}

