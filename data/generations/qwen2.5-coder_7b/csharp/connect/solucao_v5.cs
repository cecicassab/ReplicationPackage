using System;
using System.Collections.Generic;

public enum ConnectWinner
{
    White,
    Black,
    None
}

public class Connect
{
    private char[,] board;
    private int width;
    private int height;

    public Connect(string[] input)
    {
        height = input.Length;
        width = input[0].Length / 2;
        board = new char[height, width];

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                board[y, x] = input[y][x * 2];
            }
        }
    }
    
    public ConnectWinner Result()
    {
        bool whiteWins = CheckPath('O');
        bool blackWins = CheckPath('X');

        if (whiteWins) return ConnectWinner.White;
        if (blackWins) return ConnectWinner.Black;

        return ConnectWinner.None;
    }

    private bool CheckPath(char player)
    {
        if (player == 'O')
        {
            for (int x = 0; x < width; x++)
            {
                if (BFS(player, 0, x)) return true;
            }
        }
        else if (player == 'X')
        {
            for (int y = 0; y < height; y++)
            {
                if (BFS(player, y, 0)) return true;
            }
        }

        return false;
    }

    private bool BFS(char player, int startRow, int startCol)
    {
        Queue<(int, int)> queue = new Queue<(int, int)>();
        bool[,] visited = new bool[height, width];
        queue.Enqueue((startRow, startCol));
        visited[startRow, startCol] = true;

        while (queue.Count > 0)
        {
            var (currentRow, currentCol) = queue.Dequeue();

            if ((player == 'O' && currentRow == height - 1) || (player == 'X' && currentCol == width - 1))
            {
                return true;
            }

            int[] dRow = { -1, 0, 1, -1, 0, 1 };
            int[] dCol = { 0, 1, 0, -1, -1, 1 };

            for (int i = 0; i < 6; i++)
            {
                int newRow = currentRow + dRow[i];
                int newCol = currentCol + dCol[i];

                if (newRow >= 0 && newRow < height && newCol >= 0 && newCol < width && !visited[newRow, newCol] && board[newRow, newCol] == player)
                {
                    queue.Enqueue((newRow, newCol));
                    visited[newRow, newCol] = true;
                }
            }
        }

        return false;
    }
}