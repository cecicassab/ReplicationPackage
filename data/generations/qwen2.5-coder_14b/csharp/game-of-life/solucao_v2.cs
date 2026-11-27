using System;

public static class GameOfLife
{
    public static int[,] Tick(int[,] matrix)
    {
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);
        int[,] nextGeneration = new int[rows, cols];

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                int liveNeighbors = CountLiveNeighbors(matrix, i, j);

                if (matrix[i, j] == 1)
                {
                    if (liveNeighbors == 2 || liveNeighbors == 3)
                    {
                        nextGeneration[i, j] = 1;
                    }
                }
                else
                {
                    if (liveNeighbors == 3)
                    {
                        nextGeneration[i, j] = 1;
                    }
                }
            }
        }

        return nextGeneration;
    }

    private static int CountLiveNeighbors(int[,] matrix, int row, int col)
    {
        int count = 0;
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);

        for (int i = -1; i <= 1; i++)
        {
            for (int j = -1; j <= 1; j++)
            {
                if (i == 0 && j == 0) continue;

                int newRow = row + i;
                int newCol = col + j;

                if (newRow >= 0 && newRow < rows && newCol >= 0 && newCol < cols)
                {
                    count += matrix[newRow, newCol];
                }
            }
        }

        return count;
    }
}