namespace GeoViz.Data;

/// <summary>A route between two cities: the cities in order and the total distance.</summary>
public sealed record GeoRoute(IReadOnlyList<City> Cities, double Km);

public static class GeoRouting
{
    /// <summary>
    /// Shortest route between two cities (Dijkstra). The roads are the city-to-city NEAREST
    /// links, used in both directions and weighted by their distance in km.
    /// Returns null when the two cities are not connected.
    /// </summary>
    public static GeoRoute? ShortestRoute(GeoRepository repo, string fromCityId, string toCityId)
    {
        var start = repo.FindCity(fromCityId);
        var goal = repo.FindCity(toCityId);
        if (start is null || goal is null)
        {
            return null;
        }

        if (start.Id == goal.Id)
        {
            return new GeoRoute([start], 0);
        }

        var neighbours = new Dictionary<string, List<City>>(StringComparer.Ordinal);
        foreach (var (a, b) in repo.Nearest)
        {
            if (!a.StartsWith(GeoIds.CityPrefix, StringComparison.Ordinal)
                || !b.StartsWith(GeoIds.CityPrefix, StringComparison.Ordinal))
            {
                continue;
            }

            var left = repo.FindCity(GeoIds.RawId(a));
            var right = repo.FindCity(GeoIds.RawId(b));
            if (left is null || right is null)
            {
                continue;
            }

            Link(neighbours, left, right);
            Link(neighbours, right, left);
        }

        var best = new Dictionary<string, double>(StringComparer.Ordinal) { [start.Id] = 0 };
        var previous = new Dictionary<string, City>(StringComparer.Ordinal);
        var settled = new HashSet<string>(StringComparer.Ordinal);
        var queue = new PriorityQueue<City, double>();
        queue.Enqueue(start, 0);

        while (queue.TryDequeue(out var city, out var distance))
        {
            if (!settled.Add(city.Id))
            {
                continue;
            }

            if (city.Id == goal.Id)
            {
                break;
            }

            if (!neighbours.TryGetValue(city.Id, out var next))
            {
                continue;
            }

            foreach (var other in next)
            {
                var candidate = distance + GeoMath.DistanceKm(city.Lat, city.Lon, other.Lat, other.Lon);
                if (candidate < best.GetValueOrDefault(other.Id, double.MaxValue))
                {
                    best[other.Id] = candidate;
                    previous[other.Id] = city;
                    queue.Enqueue(other, candidate);
                }
            }
        }

        if (!settled.Contains(goal.Id))
        {
            return null;
        }

        var path = new List<City> { goal };
        while (previous.TryGetValue(path[^1].Id, out var before))
        {
            path.Add(before);
        }

        path.Reverse();
        return new GeoRoute(path, best[goal.Id]);
    }

    private static void Link(Dictionary<string, List<City>> map, City from, City to)
    {
        if (!map.TryGetValue(from.Id, out var list))
        {
            list = [];
            map[from.Id] = list;
        }

        if (!list.Contains(to))
        {
            list.Add(to);
        }
    }
}
