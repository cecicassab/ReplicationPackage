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
        if (HasWinner('O'))
        {
            return ConnectWinner.White;
        }
        if (HasWinner('X'))
        {
            return ConnectWinner.Black;
        }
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
                    if (player == 'O' && DepthFirstSearch(x, y, player, visited, 0, 1, 1, 0))
                    {
                        return true;
                    }
                    if (player == 'X' && DepthFirstSearch(x, y, player, visited, 1, 0, 0, 1))
                    {
                        return true;
                    }
                }
            }
        }
        return false;
    }

    private bool DepthFirstSearch(int x, int y, char player, bool[,] visited, int dx1, int dy1, int dx2, int dy2)
    {
        if (x < 0 || x >= width || y < 0 || y >= height || board[y, x] != player || visited[y, x])
        {
            return false;
        }

        visited[y, x] = true;

        if ((player == 'O' && y == height - 1) || (player == 'X' && x == width - 1))
        {
            return true;
        }

        return DepthFirstSearch(x + dx1, y + dy1, player, visited, dx1, dy1, dx2, dy2) ||
               DepthFirstSearch(x + dx2, y + dy2, player, visited, dx1, dy1, dx2, dy2) ||
               DepthFirstSearch(x + dx1 + dx2, y + dy1 + dy2, player, visited, dx1, dy1, dx2, dy2) ||
               DepthFirstSearch(x - dx1, y - dy1, player, visited, dx1, dy1, dx2, dy2) ||
               DepthFirstSearch(x - dx2, y - dy2, player, visited, dx1, dy1, dx2, dy2) ||
               DepthFirstSearch(x - dx1 - dx2, y - dy1 - dy2, player, visited, dx1, dy1, dx2, dy2);
    }
}