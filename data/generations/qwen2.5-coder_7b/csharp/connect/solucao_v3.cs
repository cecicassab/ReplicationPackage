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
        bool blackConnected = CheckConnection('O');
        bool whiteConnected = CheckConnection('X');

        if (blackConnected) return ConnectWinner.White;
        if (whiteConnected) return ConnectWinner.Black;

        return ConnectWinner.None;
    }

    private bool CheckConnection(char player)
    {
        if (player == 'O')
        {
            for (int x = 0; x < width; x++)
            {
                if (board[0, x] == player && HasPathToBottom(0, x, player)) return true;
            }
        }
        else if (player == 'X')
        {
            for (int y = 0; y < height; y++)
            {
                if (board[y, 0] == player && HasPathToRight(y, 0, player)) return true;
            }
        }

        return false;
    }

    private bool HasPathToBottom(int y, int x, char player)
    {
        if (y >= height) return true;
        if (x < 0 || x >= width || board[y, x] != player) return false;

        board[y, x] = '.'; // Mark as visited

        // Check all adjacent cells
        return HasPathToBottom(y + 1, x, player) ||
               HasPathToBottom(y, x + 1, player) ||
               HasPathToBottom(y - 1, x + 1, player);
    }

    private bool HasPathToRight(int y, int x, char player)
    {
        if (x >= width) return true;
        if (y < 0 || y >= height || board[y, x] != player) return false;

        board[y, x] = '.'; // Mark as visited

        // Check all adjacent cells
        return HasPathToRight(y, x + 1, player) ||
               HasPathToRight(y + 1, x, player) ||
               HasPathToRight(y + 1, x - 1, player);
    }
}