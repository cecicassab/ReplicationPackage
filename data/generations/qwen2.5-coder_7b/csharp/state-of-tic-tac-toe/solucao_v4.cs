public class TicTacToe
{
    private readonly string[] _rows;
    private readonly int _xCount;
    private readonly int _oCount;

    public TicTacToe(string[] rows)
    {
        if (rows.Length != 3 || rows.Any(row => row.Length != 3))
        {
            throw new ArgumentException("Invalid board size");
        }

        _rows = rows;
        _xCount = rows.Sum(row => row.Count(c => c == 'X'));
        _oCount = rows.Sum(row => row.Count(c => c == 'O'));

        if (_xCount < _oCount || _xCount - _oCount > 1)
        {
            throw new ArgumentException("Invalid turn order");
        }

        if (_xCount + _oCount > 9)
        {
            throw new ArgumentException("Invalid board state");
        }
    }

    public State State
    {
        get
        {
            if (IsWin('X'))
            {
                return State.Win;
            }
            if (IsWin('O'))
            {
                return State.Win;
            }
            if (_xCount + _oCount == 9)
            {
                return State.Draw;
            }
            return State.Ongoing;
        }
    }

    private bool IsWin(char player)
    {
        for (int i = 0; i < 3; i++)
        {
            if (_rows[i] == $"{player}{player}{player}" ||
                _rows[0][i] == player && _rows[1][i] == player && _rows[2][i] == player)
            {
                return true;
            }
        }

        return _rows[0][0] == player && _rows[1][1] == player && _rows[2][2] == player ||
               _rows[0][2] == player && _rows[1][1] == player && _rows[2][0] == player;
    }
}