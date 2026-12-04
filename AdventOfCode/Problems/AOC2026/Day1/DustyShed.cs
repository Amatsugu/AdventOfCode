using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode.Problems.AOC2026.Day1;

[ProblemInfo(2026, 1, "Dusty Shed")]
internal class DustyShed : Problem<int, int>
{
	private int[] _data = [];

	public override void CalculatePart1()
	{
		Part1 = _data.GroupBy(d => d)
			.OrderByDescending(g => g.Count())
			.Take(3)
			.Select(g => g.Key)
			.Aggregate((a, b) => a * b);
	}

	public override void CalculatePart2()
	{
		Part2 = _data.GroupBy(d => d)
			.OrderBy(g => g.Count())
			.Take(3)
			.Select(g => g.Key)
			.Aggregate((a, b) => a * b);
	}

	public override void LoadInput()
	{
		_data = ReadInputLines("input.txt").Select(int.Parse).ToArray();
	}
}
