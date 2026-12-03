Console.WriteLine("Choose a day of the month from 1-24 (obvs. not beyond today. OBVS!!)");
string? chosenDay = Console.ReadLine();

switch (chosenDay)
{
	case "1":

        List<int> ids = [.. File.ReadLines("day1.txt").Select(row => int.Parse(row))];

        var orderedGroupedIds = ids.GroupBy<int, int>(id => id)
        .Select(id => new KeyValuePair<int, int>(id.Key, id.Count()))
        .OrderByDescending(group => group.Value)
        .ToList();

        // part 1
        Console.WriteLine("1.1: Most frequently occurring multiplied: {0}", orderedGroupedIds[2].Key * orderedGroupedIds[1].Key * orderedGroupedIds[0].Key);

        // part 2
        orderedGroupedIds.Reverse();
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

        Console.WriteLine("2.1: Distance travelled: {0}", totalDistancePart1);

        // part 2
        int totalDistancePart2 = 0;

        for (int i = 0; i < repeatedWaypoints.Count; i++)
        {
            totalDistancePart2 += ((routeWaypoints.Count(w => w == repeatedWaypoints[i])) * 6) - 1;
        }

        Console.WriteLine("2.2: Distance travelled: {0}", totalDistancePart2 + 1);

        break;

    case "3":

        string[] lines = await File.ReadAllLinesAsync("day3.txt");
        int maxYLength = lines.Length;
        int maxXLength = lines[0].Length;

        Dictionary<Tuple<int, int>, bool> map = new Dictionary<Tuple<int, int>, bool>();
        int currentLineNumber = 1;

        foreach (string line in lines)
        {
            int currentCharNumber = 1;

            foreach (char point in line)
            {
                map.Add(Tuple.Create<int, int>(currentCharNumber, currentLineNumber), point == '#');

                currentCharNumber++;
            }

            currentLineNumber++;
        }

        int squareCount = 0;

        foreach (var coordinate in map)
        {
            if (coordinate.Value)
            {
                int squaredYCoord = 1;
                int squaredXCoord = 1;

                while (coordinate.Key.Item1 + squaredXCoord <= maxXLength && coordinate.Key.Item2 + squaredYCoord <= maxYLength)
                {
                    Tuple<int, int> upperRight = Tuple.Create(coordinate.Key.Item1 + squaredXCoord, coordinate.Key.Item2);
                    Tuple<int, int> lowerLeft = Tuple.Create(coordinate.Key.Item1, coordinate.Key.Item2 + squaredYCoord);
                    Tuple<int, int> lowerRight = Tuple.Create(coordinate.Key.Item1 + squaredXCoord, coordinate.Key.Item2 + squaredYCoord);

                    if (map[upperRight] && map[lowerLeft] && map[lowerRight])
                    {
                        squareCount++;
                    }

                    squaredXCoord++;
                    squaredYCoord++;
                }
            }
        }

        Console.WriteLine("3.1: Found {0} squares", squareCount);

        break;

    default:
        throw new ArgumentException("You were warned ...");
}

