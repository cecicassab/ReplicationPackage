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
    private readonly char[,] board;
    private readonly int width;
    private readonly int height;

    public Connect(string[] input)
    {
        height = input.Length;
        width = input[0].Length;
        board = new char[height, width];

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                board[y, x] = input[y][x];
            }
        }
    }

    public ConnectWinner Result()
    {
        if (HasWinner('O')) return ConnectWinner.White;
        if (HasWinner('X')) return ConnectWinner.Black;
        return ConnectWinner.None;
    }

    private bool HasWinner(char player)
    {
        bool[,] visited = new bool[height, width];

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (board[y, x] == player && !visited[y, x])
                {
                    if (player == 'O' && FloodFill(x, y, player, visited, 0, width - 1))
                        return true;
                    if (player == 'X' && FloodFill(x, y, player, visited, 0, height - 1))
                        return true;
                }
            }
        }

        return false;
    }

    private bool FloodFill(int startX, int startY, char player, bool[,] visited, int targetStart, int targetEnd)
    {
        if (startX < 0 || startX >= width || startY < 0 || startY >= height || visited[startY, startX] || board[startY, startX] != player)
            return false;

        visited[startY, startX] = true;

        if ((player == 'O' && startX == targetEnd) || (player == 'X' && startY == targetEnd))
            return true;

        int[] dx = { 1, 1, 0, -1, -1, 0 };
        int[] dy = { 0, 1, 1, 0, -1, -1 };

        for (int i = 0; i < 6; i++)
        {
            int newX = startX + dx[i];
            int newY = startY + dy[i];

            if (FloodFill(newX, newY, player, visited, targetStart, targetEnd))
                return true;
        }

        return false;
    }
}