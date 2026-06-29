using System;
using SwinGameSDK;
using CardGames.GameLogic;

namespace CardGames
{
    public class SnapGame
    {
        public static void LoadResources()
        {
            Bitmap cards;
            cards = SwinGame.LoadBitmapNamed ("Cards", "Cards.png");
            SwinGame.BitmapSetCellDetails (cards, 82, 110, 13, 5, 53);
        }

		/// <summary>
		/// Respond to the user input -- with requests affecting myGame
		/// </summary>
		/// <param name="myGame">The game object to update in response to events.</param>
		private static void HandleUserInput(Snap myGame)
		{
			SwinGame.ProcessEvents();

			// CHANGED: Spacebar now starts the game
			if (SwinGame.KeyTyped (KeyCode.vk_SPACE))
			{
				myGame.Start ();
			}

			// ADDED: Player hit logic with Left/Right Shift
			bool player0Hit = SwinGame.KeyDown(KeyCode.vk_LSHIFT);
			bool player1Hit = SwinGame.KeyDown(KeyCode.vk_RSHIFT);

			if (player0Hit && player1Hit)
			{
				// Both pressed → Dead Heat, do nothing
			}
			else if (player0Hit)
			{
				myGame.PlayerHit(0);
			}
			else if (player1Hit)
			{
				myGame.PlayerHit(1);
			}
		}

		/// <summary>
		/// Draws the game to the Window.
		/// </summary>
		/// <param name="myGame">The details of the game -- mostly top card and scores.</param>
		private static void DrawGame(Snap myGame)
		{
			SwinGame.ClearScreen(Color.White);

			Card top = myGame.TopCard;
			if (top != null)
			{
				SwinGame.DrawText ("Top Card is " + top.ToString (), Color.RoyalBlue, 0, 20);
				SwinGame.DrawText ("Player 1 score: " + myGame.Score(0), Color.RoyalBlue, 0, 30);
				SwinGame.DrawText ("Player 2 score: " + myGame.Score(1), Color.RoyalBlue, 0, 40);
				SwinGame.DrawCell (SwinGame.BitmapNamed ("Cards"), top.CardIndex, 350, 50);
			}
			else
			{
				SwinGame.DrawText ("No card played yet...", Color.RoyalBlue, 0, 20);
			}

			SwinGame.DrawCell (SwinGame.BitmapNamed ("Cards"), 52, 160, 50);
			SwinGame.RefreshScreen(60);
		}

		/// <summary>
		/// Updates the game -- it should flip the cards itself once started!
		/// </summary>
		/// <param name="myGame">The game to be updated...</param>
		private static void UpdateGame(Snap myGame)
		{
			myGame.Update();
		}

        public static void Main()
        {
            SwinGame.OpenGraphicsWindow("Snap!", 860, 500);
            LoadResources();
			Snap myGame = new Snap ();

            while(false == SwinGame.WindowCloseRequested())
            {
				HandleUserInput (myGame);
				DrawGame (myGame);
				UpdateGame (myGame);
            }
        }
    }
}