using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode.Problems.AOC2026.Day5;

[ProblemInfo(2026, 5, "Rhythmic Factory")]
internal class RhythmicFactory : Problem<int, int>
{
	private Button[] _buttons = [];

	public override void CalculatePart1()
	{
		HashSet<int> visited = [0];
		GetNumbers(visited);
		Part1 = visited.Sum();
	}

	private void GetNumbers(HashSet<int> visited, string curVal = "0", int depth = 0)
	{
		if (depth == 3)
			return;
		foreach (var button in _buttons)
		{
			var o = button.Operation(curVal);
			var v = int.Parse(o);
			if (visited.Add(v))
				GetNumbers(visited, o, depth + 1);
		}
	}

	private void GetNumbersUnbound(HashSet<int> visited, string curVal = "0")
	{
		foreach (var button in _buttons)
		{
			var o = button.Operation(curVal);
			if (o.Length > 4)
				continue;
			var v = int.Parse(o);
			if (visited.Add(v))
				GetNumbersUnbound(visited, o);
		}
	}

	public override void CalculatePart2()
	{
		HashSet<int> visited = [0];
		GetNumbersUnbound(visited);
		Part2 = visited.Sum();
	}

	public override void LoadInput()
	{
		_buttons = ReadInputText("input.txt")
			.Trim()
			.Split(' ')
			.Select(static b => b[1..^1])
			.Select(static b => new Button(b, GetOp(b)))
			.ToArray();
	}

	private static Func<string, string> GetOp(string button)
	{
		return button switch
		{
			['*', ..] => input => (int.Parse(input) * int.Parse(button[1..])).ToString(),
			['/', ..] => input => (int.Parse(input) / int.Parse(button[1..])).ToString(),
			[_, '-', '>', _] => input => input.Replace(button[0], button[^1]),
			"oct" => input => Convert.ToString(int.Parse(input), 8),
			"bksp" => input => input.Length == 1 ? "0" : input[0..^1],
			_ => input => input == "0" ? button : $"{input}{button}"
		};
	}
}

record Button(string Label, Func<string, string> Operation);