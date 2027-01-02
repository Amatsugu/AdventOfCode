using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode.Problems.AOC2026.Day6;

[ProblemInfo(2026, 6, "Obscured Airfield")]
internal class ObscuredAirfield : Problem<int, int>
{
	private Dictionary<int, Node> _graph = [];

	public override void CalculatePart1()
	{
		Part1 = UntagleGrid();
	}

	private int UntagleGrid()
	{
		var best = (id: -1, score: 0L);
		foreach (var node in _graph.Values)
		{
			var l = FindEdge(node, [], 0);
			if (l > best.score)
				best = (node.Id, l);
		}
		return best.id;
	}

	private long FindEdge2(Node from)
	{
		var open = new Queue<Node>();
		open.Enqueue(from);
		var visited = new HashSet<int>();
		while (open.Count > 0)
		{
			var curNode = open.Dequeue();

		}
		throw new NotImplementedException();
	}

	private long FindEdge(Node from, Dictionary<int, long> visited, long depth = 0)
	{
		if (visited.TryGetValue(from.Id, out var vd))
		{
			if(depth < vd)
			{
				visited[from.Id] = depth;
				return depth;
			} else
				return int.MaxValue;
		}
		visited.Add(from.Id, depth);
		if (from.Connections.Count < 4)
			return depth;
		var best = long.MaxValue;
		foreach (var connection in from.Connections)
		{
			var d = FindEdge(connection, visited, depth + 1);
			if (d < best)
				best = d;
		}
		return best;
	}

	public override void CalculatePart2()
	{
		throw new NotImplementedException();
	}

	public override void LoadInput()
	{
		var connections = ReadInputLines("input.txt");
		foreach (var line in connections)
		{
			var data = line.Split('-');
			var id = int.Parse(data[0]);
			var links = data[1].Split(',').Select(int.Parse);
			var curNode = GetOrCreateNode(id);
			foreach (var link in links)
			{
				var linkNode = GetOrCreateNode(link);
				curNode.AddConnection(linkNode);
			}
		}
	}

	private Node GetOrCreateNode(int id)
	{
		if (_graph.TryGetValue(id, out var node))
			return node;
		else
		{
			var newNode = new Node(id);
			_graph.Add(id, newNode);
			return newNode;
		}
	}
}

class Node(int id)
{
	public int Id { get; } = id;
	public List<Node> Connections { get; } = [];

	public void AddConnection(Node other)
	{
		Connections.Add(other);
		other.Connections.Add(this);
	}

	public override string ToString()
	{
		return Id.ToString();
	}
	
}

