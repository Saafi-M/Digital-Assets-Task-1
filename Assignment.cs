using System;

class GameSuite
{
	static void Main(string[] args)
	{
		bool running = true;
		while (running)
		{
			Console.Clear();
			Console.WriteLine("--- MULTI-GAME CONSOLE SUITE ---");
			Console.WriteLine("1. Naughts and Crosses (PvP)");
			Console.WriteLine("2. Rock, Paper, Scissors (PvC)");
			Console.WriteLine("3. Exit");
			Console.Write("\nSelect an option: ");
			string choice = Console.ReadLine();
			switch (choice)
			{
				case "1":
					PlayNC();
					break;
				case "2":
					PlayRPS();
					break;
				case "3":
					running = false;
					break;
				default:
					Console.WriteLine("Invalid selection. Press any key to try again.");
					Console.ReadKey();
					break;
			}
		}
	}

	static void PlayNC()
	{
		Console.WriteLine("| 1 | 2 | 3 |");
		Console.WriteLine("-------------");
		Console.WriteLine("| 4 | 5 | 6 |");
		Console.WriteLine("-------------");
		Console.WriteLine("| 7 | 8 | 9 |");
		int userNo2;
		int userNo3;
		int.TryParse(Console.ReadLine(), out userNo2);
		int.TryParse(Console.ReadLine(), out userNo3);
		Console.WriteLine($"Player 1 choose a number to replace with X");
		if (userNo2 == 1)
		{
			Console.WriteLine("| X | 2 | 3 |");
		}
		else if (userNo2 == 2)
		{
			Console.WriteLine("| 1 | X | 3 |");
		}
		else if (userNo2 == 3)
		{
			Console.WriteLine("| 1 | 2 | X |");
		}
		else if (userNo2 == 4)
		{
			Console.WriteLine("| X | 5 | 6 |");
		}
		else if (userNo2 == 5)
		{
			Console.WriteLine("| 4 | X | 6 |");
		}
		else if (userNo2 == 6)
		{
			Console.WriteLine("| 4 | 5 | X |");
		}
		else if (userNo2 == 7)
		{
			Console.WriteLine("| X | 8 | 9 |");
		}
		else if (userNo2 == 8)
		{
			Console.WriteLine("| 7 | X | 9 |");
		}
		else if (userNo2 == 9)
		{
			Console.WriteLine("| 7 | 8 | X |");
		}
		else
		{
			Console.WriteLine("Please put a number between one and nine");
		}
		
		Console.WriteLine($"Player 2 choose a number to replace with O");
		
	}

	static void PlayRPS()
	{
		static int randomNumberGenerator()
		{
			Random rand = new Random();
			int randomValue = rand.Next(1, 4);
		    return randomValue;
		}
		
			int userNo;
			Console.WriteLine("Press 1 for Rock, 2 for Paper, and 3 for scissors");
			int.TryParse(Console.ReadLine(), out userNo);
			Console.WriteLine($"The player chose {userNo}");
			int computerNo = randomNumberGenerator();
			Console.WriteLine($"The computer chose {computerNo}");
			if (computerNo == userNo) 
			{
				Console.WriteLine("It's a draw!");
			}
			else if (computerNo == 1 && userNo == 2) 
			{
				Console.WriteLine("Player wins!");
			}
			else if (computerNo == 2 && userNo == 1) 
			{
				Console.WriteLine("Player loses!");	
			}
			else if (computerNo == 3 && userNo == 1) 
			{
				Console.WriteLine("Player loses!");
			}
			else if (computerNo == 1 && userNo == 3) 
			{
				Console.WriteLine("Player wins!");
			}
			else if (computerNo == 2 && userNo == 3) 
			{
				Console.WriteLine("Player loses!");
			}
			else if (computerNo == 3 && userNo == 2) 
			{	
				Console.WriteLine("Player wins!");
			}
			else
			{
				Console.WriteLine("Please input a valid number!");
			}	
	}
}
