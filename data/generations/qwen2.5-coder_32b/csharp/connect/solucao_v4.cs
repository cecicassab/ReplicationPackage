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
                    if (player == 'O' && DepthFirstSearch(x, y, player, visited, 0, height - 1))
                    {
                        return true;
                    }
                    if (player == 'X' && DepthFirstSearch(x, y, player, visited, 0, width - 1))
                    {
                        return true;
                    }
                }
            }
        }
        return false;
    }

    private bool DepthFirstSearch(int x, int y, char player, bool[,] visited, int targetX, int targetY)
    {
        if (x == targetX || y == targetY)
        {
            return true;
        }

        visited[y, x] = true;

        int[] dx = { 0, 1, 1, 0, -1, -1 };
        int[] dy = { 1, 0, -1, -1, 0, 1 };

        for (int i = 0; i < 6; i++)
        {
            int newX = x + dx[i];
            int newY = y + dy[i];

            if (IsValid(newX, newY) && board[newY, newX] == player && !visited[newY, newX])
            {
                if (DepthFirstSearch(newX, newY, player, visited, targetX, targetY))
                {
                    return true;
                }
            }
        }

        return false;
    }

    private bool IsValid(int x, int y)
    {
        return x >= 0 && x < width && y >= 0 && y < height;
    }
}