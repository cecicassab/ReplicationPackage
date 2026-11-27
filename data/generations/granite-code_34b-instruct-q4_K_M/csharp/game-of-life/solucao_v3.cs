### Answer:
csharp

public static class GameOfLife
{
    public static int[,] Tick(int[,] matrix)
    {
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);
        int[,] result = new int[rows, cols];

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                int liveNeighbors = CountLiveNeighbors(matrix, i, j);

                if (matrix[i, j] == 1 && (liveNeighbors == 2 || liveNeighbors == 3))
                {
                    result[i, j] = 1;
                }
                else if (matrix[i, j] == 0 && liveNeighbors == 3)
                {
                    result[i, j] = 1;
                }
            }
        }

        return result;
    }

    private static int CountLiveNeighbors(int[,] matrix, int row, int col)
    {
        int liveNeighbors = 0;

        for (int i = row - 1; i <= row + 1; i++)
        {
            for (int j = col - 1; j <= col + 1; j++)
            {
                if (i >= 0 && i < matrix.GetLength(0) && j >= 0 && j < matrix.GetLength(1) && !(i == row && j == col) && matrix[i, j] == 1)
                {
                    liveNeighbors++;
                }
            }
        }

        return liveNeighbors;
    }
}