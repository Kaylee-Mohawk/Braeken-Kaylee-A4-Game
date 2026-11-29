// Include the namespaces (code libraries) you need below.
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
        public void Setup()
        {
            Window.SetTitle("Sorting Game");
            Window.SetSize(600, 800);
        }
        /// <summary>
        ///     Update runs every frame.
        /// </summary>
        public void Update()
        {
            Window.ClearBackground(250, 250, 250);
            Draw.SetLineColor(169, 169, 169);
            Draw.SetLineSize(2);
            // Red Sorting Box
            Draw.SetFillColor(226, 78, 78);
            //Draw.Rectangle(0, 220, 160, 175);
            Draw.Rectangle(0, Window.Height / 3 * 2, Window.Width / 5, Window.Height / 3);

            // Yellow Sorting Box
            Draw.SetFillColor(255, 244, 138);
            Draw.Rectangle(120, Window.Height / 3 * 2, Window.Width / 5, Window.Height / 3);

            // Green Sorting Box
            Draw.SetFillColor(146, 255, 138);
            Draw.Rectangle(240, Window.Height / 3 * 2, Window.Width / 5, Window.Height / 3);

            // Blue Sorting Box
            Draw.SetFillColor(89, 130, 246);
            Draw.Rectangle(360, Window.Height / 3 * 2, Window.Width / 5, Window.Height / 3);

            // Purple Sorting Box
            Draw.SetFillColor(170, 115, 255);
            Draw.Rectangle(480, Window.Height / 3 * 2, Window.Width / 5, Window.Height / 3);


            //Black BG for Hearts
            Draw.SetLineSize(0);
            Draw.SetFillColor(0, 0, 0);
            Draw.Rectangle(0, 0, 600, 100);
            Draw.SetFillColor(142, 142, 142);
            Draw.SetLineSize(0);


            // Hearts/Lives
            Draw.SetFillColor(200, 200, 200);
            Draw.Triangle(267, 40, 334, 40, 300, 80);
            Draw.Arc(284, 40, 36, 36, 180, 360);
            Draw.Arc(316, 40, 36, 36, 180, 360);

            Draw.Triangle(167, 40, 234, 40, 200, 80);
            Draw.Arc(184, 40, 36, 36, 180, 360);
            Draw.Arc(216, 40, 36, 36, 180, 360);

            Draw.Triangle(367, 40, 434, 40, 400, 80);
            Draw.Arc(384, 40, 36, 36, 180, 360);
            Draw.Arc(416, 40, 36, 36, 180, 360);



        }
        //public void SortingBoxes()
        //{
        // Red Sorting Box
        //Draw.Rectangle(0, Window.Height / 3 * 2, Window.Width / 5, Window.Height / 3);
        //}
    }

}
