using System;

public static class GameOfLife
{
    public static int[,] Tick(int[,] matrix)
    {
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);
        int[,] next = new int[rows, cols];

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                int liveNeighbors = 0;
                for (int x = -1; x <= 1; x++)
                {
                    for (int y = -1; y <= 1; y++)
                    {
                        if (x == 0 && y == 0) continue;
                        int newX = i + x;
                        int newY = j + y;
                        if (newX >= 0 && newX < rows && newY >= 0 && newY < cols)
                        {
                            liveNeighbors += matrix[newX, newY];
                        }
                    }
                }

                if (matrix[i, j] == 1)
                {
                    if (liveNeighbors == 2 || liveNeighbors == 3)
                    {
                        next[i, j] = 1;
                    }
                    else
                    {
                        next[i, j] = 0;
                    }
                }
                else
                {
                    if (liveNeighbors == 3)
                    {
                        next[i, j] = 1;
                    }
                    else
                    {
                        next[i, j] = 0;
                    }
                }
            }
        }

        return next;
    }
}