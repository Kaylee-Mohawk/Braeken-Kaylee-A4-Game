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

            Draw.SetLineSize(0);
            Draw.Circle(280, 105, 24);
            Draw.Circle(320, 105, 24);
            Draw.Triangle(260, 115, 340, 115, 300, 159);





        }
        //public void SortingBoxes()
        //{
        // Red Sorting Box
        //Draw.Rectangle(0, Window.Height / 3 * 2, Window.Width / 5, Window.Height / 3);
        //}
    }

}
