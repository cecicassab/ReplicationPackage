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
        bool whiteConnected = CheckConnection('O');
        bool blackConnected = CheckConnection('X');

        if (whiteConnected) return ConnectWinner.White;
        if (blackConnected) return ConnectWinner.Black;

        return ConnectWinner.None;
    }

    private bool CheckConnection(char player)
    {
        if (player == 'O')
        {
            // Check from top to bottom
            for (int x = 0; x < width; x++)
            {
                if (board[0, x] == player && IsConnected(0, x, player, new bool[height, width], 0, 1))
                {
                    return true;
                }
            }
        }
        else if (player == 'X')
        {
            // Check from left to right
            for (int y = 0; y < height; y++)
            {
                if (board[y, 0] == player && IsConnected(y, 0, player, new bool[height, width], 1, 0))
                {
                    return true;
                }
            }
        }

        return false;
    }

    private bool IsConnected(int y, int x, char player, bool[,] visited, int dy, int dx)
    {
        if (y < 0 || y >= height || x < 0 || x >= width || visited[y, x] || board[y, x] != player)
        {
            return false;
        }

        visited[y, x] = true;

        if (player == 'O' && y == height - 1)
        {
            return true;
        }
        else if (player == 'X' && x == width - 1)
        {
            return true;
        }

        return IsConnected(y + dy, x + dx, player, visited, dy, dx) ||
               IsConnected(y - dy, x - dx, player, visited, dy, dx) ||
               IsConnected(y + dy, x, player, visited, dy, dx) ||
               IsConnected(y, x + dx, player, visited, dy, dx) ||
               IsConnected(y, x - dx, player, visited, dy, dx) ||
               IsConnected(y - dy, x + dx, player, visited, dy, dx);
    }
}