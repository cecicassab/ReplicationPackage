using System;
using System.Collections.Generic;
using System.Linq;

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
        width = input[0].Length;
        board = new char[height, width];

        for (int i = 0; i < height; i++)
        {
            for (int j = 0; j < width; j++)
            {
                board[i, j] = input[i][j];
            }
        }
    }

    public ConnectWinner Result()
    {
        if (HasWon('O'))
        {
            return ConnectWinner.White;
        }
        else if (HasWon('X'))
        {
            return ConnectWinner.Black;
        }
        else
        {
            return ConnectWinner.None;
        }
    }

    private bool HasWon(char player)
    {
        if (player == 'O')
        {
            for (int i = 0; i < width; i++)
            {
                if (DFS(i, 0, player, new bool[height, width]))
                {
                    return true;
                }
            }
        }
        else if (player == 'X')
        {
            for (int i = 0; i < height; i++)
            {
                if (DFS(0, i, player, new bool[height, width]))
                {
                    return true;
                }
            }
        }

        return false;
    }

    private bool DFS(int x, int y, char player, bool[,] visited)
    {
        if (x < 0 || x >= width || y < 0 || y >= height || visited[y, x] || board[y, x] != player)
        {
            return false;
        }

        visited[y, x] = true;

        if (player == 'O' && x == width - 1)
        {
            return true;
        }

        if (player == 'X' && y == height - 1)
        {
            return true;
        }

        int[] dx = { 0, 1, 1, 0, -1, -1 };
        int[] dy = { 1, 1, 0, -1, -1, 0 };

        for (int i = 0; i < 6; i++)
        {
            if (DFS(x + dx[i], y + dy[i], player, visited))
            {
                return true;
            }
        }

        return false;
    }
}