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
                int liveNeighbors = 0;
                for (int dx = -1; dx <= 1; dx++)
                {
                    for (int dy = -1; dy <= 1; dy++)
                    {
                        if (dx == 0 && dy == 0)
                            continue;
                        int x = i + dx;
                        int y = j + dy;
                        if (x >= 0 && x < rows && y >= 0 && y < cols)
                        {
                            liveNeighbors += matrix[x, y];
                        }
                    }
                }
                
                int current = matrix[i, j];
                if (current == 1)
                {
                    if (liveNeighbors == 2 || liveNeighbors == 3)
                    {
                        nextGeneration[i, j] = 1;
                    }
                    else
                    {
                        nextGeneration[i, j] = 0;
                    }
                }
                else
                {
                    if (liveNeighbors == 3)
                    {
                        nextGeneration[i, j] = 1;
                    }
                    else
                    {
                        nextGeneration[i, j] = 0;
                    }
                }
            }
        }
        
        return nextGeneration;
    }
}