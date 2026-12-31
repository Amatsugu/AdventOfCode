using System.Collections.Frozen;
using System.Diagnostics.CodeAnalysis;

namespace AdventOfCode.Problems.AOC2026.Day3;

[ProblemInfo(2026, 3, "Foggy Forest")]
internal class FoggyForest : Problem<int, int>
{
	private string[] _data = [];
	private Vec2i _size = Vec2i.Zero;

	public override void CalculatePart1()
	{
		var squares = new List<Square>();
		for (var y = 0; y < _data.Length; y++)
		{
			var row = _data[y];
			for (var x = 0; x < row.Length; x++)
			{
				var val = row[x];
				if (val != '#')
					continue;
				var pos = new Vec2i(x, y);
				for (var i = 1; i < _size.X; i++)
				{
					if (squares.Any(s => s.Match(pos, i)))
						continue;
					if (DetectSquare(pos, 1, i, out var _))
					{
						squares.Add(new Square(pos, i));
						Part1++;
					}
				}
			}
		}
	}

	public override void CalculatePart2()
	{
		var points = new List<Vec2i>();
		var squares = new List<AngledSquare>();

		for (var y = 0; y < _data.Length; y++)
		{
			var row = _data[y];
			for (var x = 0; x < row.Length; x++)
			{
				if (row[x] == '#')
					points.Add((x, y));
			}
		}

		foreach (var p1 in points)
		{
			foreach (var p2 in points)
			{
				if(p2 == p1)
					continue;
				if (DetectAngledSquare(p1, p2, out var corners))
				{
					var slope = p1 - p2;
					if (squares.Any(s => s.Match(corners)))
						continue;
					squares.Add(new AngledSquare(corners));
				}
			}
		}
		Part2 = squares.Count;
	}

	private bool DetectAngledSquare(Vec2i a, Vec2i b, [NotNullWhen(true)] out FrozenSet<Vec2i>? corners)
	{
		var slope = a - b;
		var slope2 = slope.Rotate90CW();
		var c = b + slope2;
		var d = a + slope2;
		corners = null;
		if (!IsInBounds(c) || !IsInBounds(d))
			return false;
		if (HasTree(c) && HasTree(d))
		{
			corners = [a, b, c, d];
			return true;
		}
		return false;
	}

	private bool DetectSquare(Vec2i pos, Vec2i dir, int dist, [NotNullWhen(true)] out FrozenSet<Vec2i>? points)
	{
		points = null;
		var scale = dir * dist;
		var p2 = pos + scale;
		if (!IsInBounds(p2))
			return false;
		if (!HasTree(p2))
			return false;
		var pY = pos + scale with { X = 0 };
		var pX = pos + scale with { Y = 0 };

		if (!IsInBounds(pX) || !IsInBounds(pY))
			return false;
		if (!HasTree(pX) || !HasTree(pY))
			return false;
		points = [pos, pX, p2, pY];
		return true;
	}

	private bool HasTree(Vec2i pos) => _data[pos.Y][pos.X] == '#';

	private bool IsInBounds(Vec2i pos)
	{
		if(pos.X < 0 || pos.Y < 0)
			return false;
		if(pos.X >= _size.X || pos.Y >= _size.Y)
			return false;
		return true;

	}

	public override void LoadInput()
	{
		_data = ReadInputLines("input.txt");
		_size = new Vec2i(_data[0].Length, _data.Length);
	}
}

record AngledSquare(FrozenSet<Vec2i> Points)
{
	public bool Match(FrozenSet<Vec2i> corners)
	{
		return corners.All(Points.Contains);
	}
}

record Square(Vec2i Point, int Size)
{
	public bool Match(Vec2i corner, int size)
	{
		if (size != Size)
			return false;
		return Point == corner;
	}

	public override string ToString()
	{
		return $"[{Point}] - Size: {Size}";
	}
}

class SquareNode(Vec2i point)
{
	public Vec2i Point => point;
	public List<Vec2i> Connections { get; } = [];
}