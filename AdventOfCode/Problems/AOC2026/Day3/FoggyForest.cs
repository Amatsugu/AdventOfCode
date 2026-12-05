namespace AdventOfCode.Problems.AOC2026.Day3;

[ProblemInfo(2026, 3, "Foggy Forest")]
internal class FoggyForest : Problem
{
	private string[] _data = [];

	public override void CalculatePart1()
	{
		for (var y = 0; y < _data.Length; y++)
		{
			var row = _data[y];
			for (var x = 0; x < row.Length; x++)
			{
				var val = row[x];
				var pos = new Vec2i(x, y);
				for (var i = 1; i < row.Length; i++)
				{
					if (DetectSquare(pos, 0, i))
					{

					}
				}
			}
		}
	}

	public override void CalculatePart2()
	{
		throw new NotImplementedException();
	}

	private bool DetectSquare(Vec2i pos, int dir, int dist)
	{
		return false;
	}

	private static Vec2i[] GetPoints(Vec2i origin, int dir, int size)
	{
		throw new NotImplementedException();
	}

	public override void LoadInput()
	{
		_data = ReadInputLines("sample.txt");
	}
}

