using System;

public static class GameOfLife
{
    public static int[,] Tick(int[,] matrix)
    {
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);
        int[,] nextGen = new int[rows, cols];

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                int liveNeighbors = CountLiveNeighbors(matrix, i, j);

                if (matrix[i, j] == 1)
                {
                    // Any live cell with two or three live neighbors lives on
                    if (liveNeighbors == 2 || liveNeighbors == 3)
                    {
                        nextGen[i, j] = 1;
                    }
                }
                else
                {
                    // Any dead cell with exactly three live neighbors becomes a live cell
                    if (liveNeighbors == 3)
                    {
                        nextGen[i, j] = 1;
                    }
                }
            }
        }

        return nextGen;
    }

    private static int CountLiveNeighbors(int[,] matrix, int row, int col)
    {
        int liveNeighbors = 0;
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);

        for (int i = Math.Max(0, row - 1); i <= Math.Min(rows - 1, row + 1); i++)
        {
            for (int j = Math.Max(0, col - 1); j <= Math.Min(cols - 1, col + 1); j++)
            {
                if (i != row || j != col)
                {
                    liveNeighbors += matrix[i, j];
                }
            }
        }

        return liveNeighbors;
    }
}