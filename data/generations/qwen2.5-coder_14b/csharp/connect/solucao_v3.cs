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
            for (int j = 0; j < width; j++)
            {
                if (DFS(0, j, player, new bool[height, width]))
                {
                    return true;
                }
            }
        }
        else if (player == 'X')
        {
            for (int i = 0; i < height; i++)
            {
                if (DFS(i, 0, player, new bool[height, width]))
                {
                    return true;
                }
            }
        }

        return false;
    }

    private bool DFS(int row, int col, char player, bool[,] visited)
    {
        if (row < 0 || row >= height || col < 0 || col >= width || visited[row, col] || board[row, col] != player)
        {
            return false;
        }

        visited[row, col] = true;

        if (player == 'O' && col == width - 1)
        {
            return true;
        }
        else if (player == 'X' && row == height - 1)
        {
            return true;
        }

        int[] rowDirections = { -1, -1, 0, 1, 1, 0 };
        int[] colDirections = { 0, 1, 1, 0, -1, -1 };

        for (int d = 0; d < 6; d++)
        {
            if (DFS(row + rowDirections[d], col + colDirections[d], player, visited))
            {
                return true;
            }
        }

        return false;
    }
}