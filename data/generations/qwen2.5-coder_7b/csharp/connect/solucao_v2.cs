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
        bool blackConnected = CheckConnection('B');
        bool whiteConnected = CheckConnection('W');

        if (blackConnected) return ConnectWinner.Black;
        if (whiteConnected) return ConnectWinner.White;

        return ConnectWinner.None;
    }

    private bool CheckConnection(char player)
    {
        if (player == 'B')
        {
            // Check from top to bottom
            for (int x = 0; x < width; x++)
            {
                if (board[0, x] == player && IsConnected(player, 0, x, new bool[height, width], 0, 1))
                {
                    return true;
                }
            }
        }
        else if (player == 'W')
        {
            // Check from left to right
            for (int y = 0; y < height; y++)
            {
                if (board[y, 0] == player && IsConnected(player, y, 0, new bool[height, width], 1, 0))
                {
                    return true;
                }
            }
        }

        return false;
    }

    private bool IsConnected(char player, int y, int x, bool[,] visited, int dy, int dx)
    {
        if (y < 0 || y >= height || x < 0 || x >= width || visited[y, x] || board[y, x] != player)
        {
            return false;
        }

        visited[y, x] = true;

        if (player == 'B' && y == height - 1)
        {
            return true;
        }
        else if (player == 'W' && x == width - 1)
        {
            return true;
        }

        return IsConnected(player, y + dy, x + dx, visited, dy, dx) ||
               IsConnected(player, y - dy, x - dx, visited, -dy, -dx) ||
               IsConnected(player, y + dy, x, visited, dy, 0) ||
               IsConnected(player, y, x + dx, visited, 0, dx) ||
               IsConnected(player, y, x - dx, visited, 0, -dx) ||
               IsConnected(player, y - dy, x, visited, -dy, 0);
    }
}