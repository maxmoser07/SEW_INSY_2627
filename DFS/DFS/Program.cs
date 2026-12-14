using System;
using System.Collections.Generic;

// Node class representing a node in a graph
public class Node
{
    public string Name { get; set; }
    public List<Node> Neighbors { get; set; }
    public bool Visited { get; set; }

    public Node(string name)
    {
        Name = name;
        Neighbors = new List<Node>();
        Visited = false;
    }

    public void AddNeighbor(Node neighbor)
    {
        if (!Neighbors.Contains(neighbor))
            Neighbors.Add(neighbor);
    }

    public override string ToString() => Name;
}

public class GraphSearch
{
    // ---------- BFS ----------
    public static List<Node> BFS(Node start, Node goal)
    {
        if (start == null) return null;
        if (start == goal) return new List<Node> { start };

        var queue = new Queue<Node>();
        var visited = new HashSet<Node>();
        var parent = new Dictionary<Node, Node>();

        queue.Enqueue(start);
        visited.Add(start);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();

            foreach (var neighbor in current.Neighbors)
            {
                if (visited.Contains(neighbor)) continue;

                visited.Add(neighbor);
                parent[neighbor] = current;

                if (neighbor == goal)
                    return BuildPath(parent, start, goal);

                queue.Enqueue(neighbor);
            }
        }

        return null; // No path found
    }

    // ---------- DFS (recursive) ----------
    public static List<Node> DFS(Node start, Node goal)
    {
        if (start == null) return null;

        var visited = new HashSet<Node>();
        var parent = new Dictionary<Node, Node>();

        bool found = DFSRecursive(start, goal, visited, parent);

        return found ? BuildPath(parent, start, goal) : null;
    }

    private static bool DFSRecursive(Node current, Node goal,
        HashSet<Node> visited, Dictionary<Node, Node> parent)
    {
        if (current == goal) return true;

        visited.Add(current);

        foreach (var neighbor in current.Neighbors)
        {
            if (visited.Contains(neighbor)) continue;

            parent[neighbor] = current;

            if (DFSRecursive(neighbor, goal, visited, parent))
                return true;
        }

        return false;
    }

    // ---------- DFS (iterative using stack) ----------
    public static List<Node> DFSIterative(Node start, Node goal)
    {
        if (start == null) return null;

        var stack = new Stack<Node>();
        var visited = new HashSet<Node>();
        var parent = new Dictionary<Node, Node>();

        stack.Push(start);

        while (stack.Count > 0)
        {
            var current = stack.Pop();

            if (visited.Contains(current)) continue;
            visited.Add(current);

            if (current == goal)
                return BuildPath(parent, start, goal);

            // Push in reverse to preserve order (optional)
            for (int i = current.Neighbors.Count - 1; i >= 0; i--)
            {
                var neighbor = current.Neighbors[i];
                if (!visited.Contains(neighbor))
                {
                    parent[neighbor] = current;
                    stack.Push(neighbor);
                }
            }
        }

        return null;
    }

    // ---------- Helper: reconstruct path ----------
    private static List<Node> BuildPath(Dictionary<Node, Node> parent, Node start, Node goal)
    {
        var path = new List<Node>();
        var current = goal;

        while (current != null)
        {
            path.Add(current);
            if (current == start) break;
            current = parent.ContainsKey(current) ? parent[current] : null;
        }

        path.Reverse();
        return path;
    }
}

// ---------- Demo ----------
public class Program
{
    public static void Main()
    {
        // Build a sample graph:
        //        A
        //      /   \
        //     B     C
        //    / \   / \
        //   D   E F   G
        //        |
        //        H
        var a = new Node("A");
        var b = new Node("B");
        var c = new Node("C");
        var d = new Node("D");
        var e = new Node("E");
        var f = new Node("F");
        var g = new Node("G");
        var h = new Node("H");

        a.AddNeighbor(b); a.AddNeighbor(c);
        b.AddNeighbor(a); b.AddNeighbor(d); b.AddNeighbor(e);
        c.AddNeighbor(a); c.AddNeighbor(f); c.AddNeighbor(g);
        e.AddNeighbor(b); e.AddNeighbor(h);
        d.AddNeighbor(b);
        f.AddNeighbor(c);
        g.AddNeighbor(c);
        h.AddNeighbor(e);

        Console.WriteLine("BFS from A to H:");
        PrintPath(GraphSearch.BFS(a, h));

        Console.WriteLine("\nDFS (recursive) from A to H:");
        PrintPath(GraphSearch.DFS(a, h));

        Console.WriteLine("\nDFS (iterative) from A to H:");
        PrintPath(GraphSearch.DFSIterative(a, h));

        Console.WriteLine("\nBFS from A to G:");
        PrintPath(GraphSearch.BFS(a, g));
    }

    private static void PrintPath(List<Node> path)
    {
        if (path == null)
        {
            Console.WriteLine("  No path found.");
            return;
        }
        Console.WriteLine("  " + string.Join(" -> ", path));
    }
}