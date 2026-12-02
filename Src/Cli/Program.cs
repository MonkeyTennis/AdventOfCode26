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

        Console.WriteLine("Most frequently occurring multiplied: {0}", orderedGroupedIds[2].Key * orderedGroupedIds[1].Key * orderedGroupedIds[0].Key);
        orderedGroupedIds.Reverse();
        Console.WriteLine("Least frequently occurring multiplied: {0}", orderedGroupedIds[2].Key * orderedGroupedIds[1].Key * orderedGroupedIds[0].Key);

        break;

    case "2":

        List<char> repeatedWaypoints = [.. "roygbv"];

        List<char> routeWaypoints = [.. File.ReadAllText("day2.txt")];

        int previousPosition = 0;
        int totalDistance = 0;

        foreach (char routeWaypoint in routeWaypoints)
        {
            int newPosition = repeatedWaypoints.IndexOf(routeWaypoint);

            if (newPosition == previousPosition)
            {
                totalDistance += repeatedWaypoints.Count;
            }
            else if (newPosition > previousPosition) {
                totalDistance += (newPosition - previousPosition);
            }
            else
            {
                totalDistance += (repeatedWaypoints.Count - (previousPosition - newPosition));
            }

            previousPosition = newPosition;
        }

        Console.WriteLine("Distance travelled: {0}", totalDistance);

        break;

    default:
        throw new ArgumentException("You were warned ...");
}

