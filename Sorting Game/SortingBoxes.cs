using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace MohawkGame2D
{
    public static class SortingBoxes
    {
        // Colors
        public static Color[] boxColors = new Color[]
        {
            new Color(226, 78, 78), // red
            new Color(255, 244, 138), // yellow
            new Color(146, 255, 138), // green
            new Color(89, 130, 246), // blue
            new Color(170, 115, 255), // purple
        };

        public static Vector2[] boxPositions = new Vector2[]
        {
            new Vector2(0, 0),
            new Vector2(0, 0),
            new Vector2(0, 0),
            new Vector2(0, 0),
            new Vector2(0, 0),
        };
        //
        private const int boxHeight = 80;
        private static int boxWidth = Window.Width / boxColors.Length;
        private static int arrayLength = boxColors.Length;

        public static void Setup()
        {
            for (int i = 0; i < arrayLength; i++)
            {
                Vector2 boxPosition = new Vector2(i * boxWidth, Window.Height - boxHeight);
                boxPositions[i] = boxPosition;
            }
        }

        public static void Update()
        {
            // box settings

            for (int i = 0; i < arrayLength; i++)
            {
                Draw.LineSize = 5;
                Draw.LineColor = new Color(169, 169, 169);

                Draw.FillColor = boxColors[i];
                Vector2 boxPosition = new Vector2(i * boxWidth, Window.Height - boxHeight);
                Draw.Rectangle(boxPosition, new Vector2(boxWidth, boxHeight));
                boxPositions[i] = boxPosition;
            }
        }

        // Box collision
        public static int CollidingWithBox(Vector2 position)
        {
            for (int i = 0; i < boxPositions.Length; i++)
            {
                Vector2 subtr = position - (boxPositions[i] + new Vector2(boxWidth/2, boxWidth/2));
                float boxDistance = subtr.Length();

                if (boxDistance <= boxWidth)
                {
                    return i;
                }
            }
            return -1;
        }

    }
}
