using System.Text;

namespace AdventOfCode.Problems.AOC2026.Day4;

[ProblemInfo(2026, 4, "Perilous Pier")]
internal class PerilousPier : Problem
{
	private string[] _barcodes = [];

	public override void CalculatePart1()
	{
		Console.WriteLine();
		//Console.WriteLine(GetMinimalInstructions(_barcodes[0]));
		Console.WriteLine(GetMinimalInstructions(_barcodes[2]));
	}

	private static string GetMinimalInstructions(string barcode) 
	{
		var seq = new StringBuilder();
		var matchLen = 0;
		for (int i = 0; i < barcode.Length; i++)
		{
			if(seq.Length == 0)
			{
				seq.Append(barcode[i]);
				continue;
			}
			if (seq[matchLen] == barcode[i])
			{
				matchLen++;
				matchLen %= seq.Length;
			}
			else if (seq[matchLen] == '?' && barcode[i] != '?' && matchLen > 0)
			{
				seq[matchLen] = barcode[i];
				matchLen++;
				matchLen %= seq.Length;
			}
			else if (barcode[i] == '?')
			{
				seq.Append(barcode[i]);
				matchLen++;
			}
			else
			{
				if (seq[0] == '?')
					seq[0] = barcode[i];
				else
					seq.Append(barcode[i]);
				matchLen = 0;
			}

		}
		return seq.ToString();
	}

	public override void CalculatePart2()
	{
		throw new NotImplementedException();
	}

	public override void LoadInput()
	{
		_barcodes = ReadInputLines("sample.txt");
	}
}