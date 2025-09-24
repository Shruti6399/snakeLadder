using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
	const int BoardSize = 100;

	static void Main()
	{
		var sankesandLadder = new Dictionary<int, int>
		{
			{ 2, 38 }, { 7, 14 }, { 8, 31 }, { 15, 26 }, { 21, 42 },
			{ 28, 84 }, { 36, 44 }, { 51, 67 }, { 71, 91 }, { 78, 98 },
			{ 87, 94 }, { 16, 6 }, { 46, 25 }, { 49, 11 }, { 62, 19 },
			{ 64, 60 }, { 74, 53 }, { 89, 68 }, { 92, 88 }, { 95, 75 },
			{ 99, 80 }
		};

		Console.Write("Enter player count: ");
		int playerCount = int.Parse(Console.ReadLine());

		var players = new List<string>();
		for (int i = 0; i < playerCount; i++)
		{
			Console.Write($"Enter name of player {i + 1}: ");
			players.Add(Console.ReadLine());
		}

		var positions = new int[playerCount];
		var rollHistory = new List<List<int>>(playerCount);
		for (int i = 0; i < playerCount; i++) rollHistory.Add(new List<int>());

		var randomNumnerGeneration = new Random();
		int temp = -1;

		for (int turn = 0; temp == -1; turn++)
		{
			int currentPlayer = turn % playerCount;
			int roll = randomNumnerGeneration.Next(1, 7);
			rollHistory[currentPlayer].Add(roll);

			int currentPosition = positions[currentPlayer] + roll;
			if (currentPosition <= BoardSize)
			{
				positions[currentPlayer] = currentPosition;

				if (sankesandLadder.TryGetValue(positions[currentPlayer], out int dest))
					positions[currentPlayer] = dest;

				if (positions[currentPlayer] == BoardSize)
					temp = currentPlayer;
			}
		}

		Console.WriteLine("\n--- Result ---");
		for (int i = 0; i < playerCount; i++)
		{
			Console.WriteLine($"{players[i]} - {string.Join("", rollHistory[i])}");
		}

		Console.WriteLine($"\n{players[temp]} won!");
	}
}
