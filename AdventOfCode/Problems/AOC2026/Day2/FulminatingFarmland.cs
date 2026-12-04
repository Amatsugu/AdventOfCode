using System;
using System.Collections.Generic;
using System.Text;

using static Google.Protobuf.Reflection.SourceCodeInfo.Types;

namespace AdventOfCode.Problems.AOC2026.Day2;

[ProblemInfo(2026, 2, "Fulminating Farmland")]
internal class FulminatingFarmland : Problem<int, int>
{
	public static char[] WAYPOINTS = ['r', 'o', 'y', 'g', 'b', 'v'];
	private char[] _instructions = [];

	public override void CalculatePart1()
	{
		var location = 0;
		foreach (var target in _instructions)
		{
			location += FindWaypoint(target, location);
		}
		Part1 = location;
	}

	private static int FindWaypoint(char waypoint, int idx)
	{
		var dist = 1;
		while (WAYPOINTS[(++idx) % WAYPOINTS.Length] != waypoint)
		{
			dist++;
		}
		return dist;
	}

	public override void CalculatePart2()
	{
		var optimal = RewriteProgram(_instructions);
		foreach (var target in optimal)
		{
			Part2 += FindWaypoint(target, Part2);
		}
	}

	private static char[] RewriteProgram(char[] program)
	{
		var newProgram = program.ToArray();
		var from = WAYPOINTS[0];
		for (int i = 0; i < program.Length; i++)
		{
			var best = FindBestWaypoint(newProgram, i, from);
			if (best == i)
			{
				from = newProgram[i];
				continue;
			}
			(newProgram[i], newProgram[best]) = (newProgram[best], newProgram[i]);
			from = newProgram[i];
			newProgram.Print();
		}
		return newProgram;
	}

	private static int FindBestWaypoint(char[] program, int idx, char from)
	{
		var compiled = program.Select(i => WAYPOINTS.IndexOf(i)).ToArray();
		var startIdx = compiled[idx];
		var fromIdx = WAYPOINTS.IndexOf(from);
		var bestWp = idx;
		var bestDist = GetDist(fromIdx, compiled[idx]);
		for (int i = idx; i < program.Length; i++)
		{
			var dist = GetDist(fromIdx, compiled[i]);
			if(dist > bestDist)
			{
				bestDist = dist;
				bestWp = i;
			}
		}
		return bestWp;
	}

	private static int GetDist(char from, char to)
	{
		return GetDist(WAYPOINTS.IndexOf(from), WAYPOINTS.IndexOf(to));
	}

	private static int GetDist(int from, int to)
	{
		if (from == to)
			return WAYPOINTS.Length;
		if(to < from)
			to += WAYPOINTS.Length;
		return to - from;
	}

	public override void LoadInput()
	{
		_instructions = ReadInputText("input.txt").Trim().ToCharArray();
	}
}
