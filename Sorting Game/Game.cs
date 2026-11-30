// Include the namespaces (code libraries) you need below.
//using Sorting_Game;
using System;
using System.Numerics;

// The namespace your code is in.
namespace MohawkGame2D
{
    /// <summary>
    ///     Your game code goes inside this class!
    /// </summary>
    public class Game
    {
        /// <summary>
        ///     Setup runs once before the game loop begins.
        /// </summary>
        public static int defaultHealth = 3;
        public static int health = 3;
        public static int score = 0;
        // colors
        Color heartRed = new Color(255, 125, 146);
        Color heartGray = new Color(167, 167, 167);

        public void Setup()
        {
            Window.SetTitle("Sorting Game");
            Window.SetSize(600, 800);
            SortingBoxes.Setup();
            Dropper.Setup();
        }
        /// <summary>
        ///     Update runs every frame.
        /// </summary>
        public void Update()
        {
            Window.ClearBackground(250, 250, 250);

            SortingBoxes.Update();
            //Obstacles.Update();
            Dropper.Update();


            //Black BG for Hearts
            Draw.SetLineSize(0);
            Draw.SetFillColor(0, 0, 0);
            Draw.Rectangle(0, 0, 600, 100);
            Draw.SetFillColor(142, 142, 142);
            Draw.SetLineSize(0);

            // Hearts/Lives
            Draw.SetFillColor(200, 200, 200);

            if (health >= 1)
            {
                Draw.SetFillColor(heartRed);
            }
            else
            {
                Draw.SetFillColor(heartGray);
            }
            Draw.Triangle(267, 40, 334, 40, 300, 80);
            Draw.Arc(284, 40, 36, 36, 180, 360);
            Draw.Arc(316, 40, 36, 36, 180, 360);

            if (health >= 2)
            {
                Draw.SetFillColor(heartRed);
            }
            else
            {
                Draw.SetFillColor(heartGray);
            }
            Draw.Triangle(167, 40, 234, 40, 200, 80);
            Draw.Arc(184, 40, 36, 36, 180, 360);
            Draw.Arc(216, 40, 36, 36, 180, 360);

            if (health >= 3)
            {
                Draw.SetFillColor(heartRed);
            }
            else
            {
                Draw.SetFillColor(heartGray);
            }
            Draw.Triangle(367, 40, 434, 40, 400, 80);
            Draw.Arc(384, 40, 36, 36, 180, 360);
            Draw.Arc(416, 40, 36, 36, 180, 360);

            Text.Color = Color.White;
            Text.Size = 30;
            Text.Draw($"Score: {score}", 10, 10);


            /// Reset game
            /// 
            if (health <= 0)
            {
                score = 0;
                Text.Color = heartRed;
                Text.Size = 60;
                Text.Draw("Game over!", Window.Width / 4, Window.Width / 2);
            }
            if (Input.IsMouseButtonPressed(MouseButton.Left) && health <= 0)
            {
                health = defaultHealth;
            }
        }
        //public void SortingBoxes()
        //{
        // Red Sorting Box
        //Draw.Rectangle(0, Window.Height / 3 * 2, Window.Width / 5, Window.Height / 3);
        //}
    }

}
