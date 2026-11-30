using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Numerics;
using System.Text;
using System.Threading.Tasks.Sources;

namespace MohawkGame2D
{
    internal class Dropper
    {
        // settings
        public static Vector2 position = new Vector2(Window.Width/2, 100);
        private static int radius = 25;
        public static int speed = 400;
        // variables
        public static Color currentColor;
        public static bool dropping = false;
        public static Vector2 ballPosition = Vector2.Zero;

        private static void DrawDropper()
        {
            Draw.SetFillColor(169, 169, 169);
            Draw.SetLineSize(0);
            Draw.Rectangle(position.X - 20, position.Y, 40, 85); // body
            Draw.Rectangle(position.X - 40, position.Y + 85, 80, 30); // lower bar
        }

        private static void ChooseNextColor()
        {
            int arrayLength = SortingBoxes.boxColors.Length;
            int randomNumber = Random.Integer(0, arrayLength);
            currentColor = SortingBoxes.boxColors[randomNumber];
        }

        public static void DrawBall()
        {
            Draw.SetLineColor(169, 169, 169);
            Draw.SetLineSize(5);
            Draw.SetFillColor(currentColor);
            Draw.Circle(ballPosition, radius);
        }

        public static void Setup()
        {
            ChooseNextColor();
        }


        public static void Update()
        {
            Vector2 mousePosition = Input.GetMousePosition();
            position = new Vector2(mousePosition.X, position.Y);

            // player input
            if (Input.IsMouseButtonPressed(MouseButton.Left) && dropping == false && Game.health > 0)
            {
                dropping = true;
            }

            // ball position
            if (!dropping)
            {
                ballPosition = new Vector2(position.X, position.Y + 85 + 30);
            }
            else
            {
                ballPosition.Y += speed * Time.DeltaTime;

                int collisionNumber = SortingBoxes.CollidingWithBox(ballPosition);
                if (collisionNumber != -1)
                {
                    Color collisionColor = SortingBoxes.boxColors[collisionNumber];
                    if (collisionColor == currentColor)
                    {
                        dropping = false;
                        Game.score++;
                        ChooseNextColor();
                    }
                    else
                    {
                        Game.health--;
                        dropping = false;
                        ChooseNextColor();
                    }
                }
            }

            DrawBall();
            DrawDropper();
        }


    }
}
