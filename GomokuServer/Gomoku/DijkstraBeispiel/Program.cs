using System.Collections.Generic;

Console.WriteLine("Dijkstra-Beispiel: Lieferdienst zwischen Stadtstationen");
Console.WriteLine();

var graph = new Dictionary<string, List<(string to, int cost)>>
{
    ["Lager"] = new() { ("Baeckerei", 4), ("Schule", 2) },
    ["Baeckerei"] = new() { ("Lager", 4), ("Schule", 1), ("Park", 5) },
    ["Schule"] = new() { ("Lager", 2), ("Baeckerei", 1), ("Bahnhof", 7) },
    ["Park"] = new() { ("Baeckerei", 5), ("Bahnhof", 2), ("Krankenhaus", 6) },
    ["Bahnhof"] = new() { ("Schule", 7), ("Park", 2), ("Krankenhaus", 1) },
    ["Krankenhaus"] = new() { ("Park", 6), ("Bahnhof", 1) }
};

var start = "Lager";
var (distances, previous) = Dijkstra(graph, start);

Console.WriteLine($"Startknoten: {start}");
Console.WriteLine("Kuerzeste Wege:");
Console.WriteLine();

foreach (var destination in graph.Keys.OrderBy(node => distances[node]))
{
    var path = BuildPath(previous, start, destination);
    Console.WriteLine(
        $"{start} -> {destination}: {distances[destination],2} Minuten | Pfad: {string.Join(" -> ", path)}");
}

static (Dictionary<string, int> distances, Dictionary<string, string?> previous) Dijkstra(
    Dictionary<string, List<(string to, int cost)>> graph,
    string start)
{
    var distances = graph.Keys.ToDictionary(node => node, _ => int.MaxValue);
    var previous = graph.Keys.ToDictionary(node => node, _ => (string?)null);
    var visited = new HashSet<string>();
    var pq = new PriorityQueue<string, int>();

    distances[start] = 0;
    pq.Enqueue(start, 0);

    while (pq.Count > 0)
    {
        var current = pq.Dequeue();

        if (!visited.Add(current))
        {
            continue;
        }

        foreach (var (next, cost) in graph[current])
        {
            var newDistance = distances[current] + cost;

            if (newDistance < distances[next])
            {
                distances[next] = newDistance;
                previous[next] = current;
                pq.Enqueue(next, newDistance);
            }
        }
    }

    return (distances, previous);
}

static List<string> BuildPath(
    Dictionary<string, string?> previous,
    string start,
    string destination)
{
    var path = new List<string>();
    string? current = destination;

    while (current is not null)
    {
        path.Add(current);
        current = previous[current];
    }

    path.Reverse();

    return path.Count > 0 && path[0] == start ? path : new List<string>();
}
