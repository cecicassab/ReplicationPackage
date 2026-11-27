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
                for (int di = -1; di <= 1; di++)
                {
                    for (int dj = -1; dj <= 1; dj++)
                    {
                        if (di == 0 && dj == 0) continue;
                        int ni = i + di;
                        int nj = j + dj;
                        if (ni >= 0 && ni < rows && nj >= 0 && nj < cols)
                        {
                            liveNeighbors += matrix[ni, nj];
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