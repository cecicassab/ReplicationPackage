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
        if (HasWon('O', (x, y) => x == 0, (x, y) => x == height - 1))
        {
            return ConnectWinner.White;
        }
        if (HasWon('X', (x, y) => y == 0, (x, y) => y == width - 1))
        {
            return ConnectWinner.Black;
        }
        return ConnectWinner.None;
    }

    private bool HasWon(char player, Func<int, int, bool> startCondition, Func<int, int, bool> endCondition)
    {
        var visited = new bool[height, width];
        for (int y = 0; y < width; y++)
        {
            if (startCondition(0, y) && board[0, y] == player && Dfs(0, y, visited, player, endCondition))
            {
                return true;
            }
        }
        return false;
    }

    private bool Dfs(int x, int y, bool[,] visited, char player, Func<int, int, bool> endCondition)
    {
        if (endCondition(x, y))
        {
            return true;
        }

        visited[x, y] = true;

        var directions = new List<(int, int)>
        {
            (0, 1), (1, 0), (1, -1), (0, -1), (-1, 0), (-1, 1)
        };

        foreach (var (dx, dy) in directions)
        {
            int newX = x + dx;
            int newY = y + dy;

            if (newX >= 0 && newX < height && newY >= 0 && newY < width &&
                !visited[newX, newY] && board[newX, newY] == player)
            {
                if (Dfs(newX, newY, visited, player, endCondition))
                {
                    return true;
                }
            }
        }

        return false;
    }
}