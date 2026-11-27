using System;

public static class GameOfLife
{
    public static int[,] Tick(int[,] matrix)
    {
        int width = matrix.GetLength(0);
        int height = matrix.GetLength(1);
        int[,] next = new int[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                int alive = CountAliveNeighbors(matrix, x, y);

                if (matrix[x, y] == 1 && (alive == 2 || alive == 3))
                {
                    next[x, y] = 1;
                }
                else if (matrix[x, y] == 0 && alive == 3)
                {
                    next[x, y] = 1;
                }
            }
        }

        return next;
    }

    private static int CountAliveNeighbors(int[,] matrix, int x, int y)
    {
        int width = matrix.GetLength(0);
        int height = matrix.GetLength(1);
        int alive = 0;

        for (int i = -1; i <= 1; i++)
        {
            for (int j = -1; j <= 1; j++)
            {
                if (i == 0 && j == 0) continue;

                int neighborX = (x + i + width) % width;
                int neighborY = (y + j + height) % height;

                if (matrix[neighborX, neighborY] == 1)
                {
                    alive++;
                }
            }
        }

        return alive;
    }
}