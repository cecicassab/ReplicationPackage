public class TicTacToe
{
    private readonly string[] _rows;

    public TicTacToe(string[] rows)
    {
        _rows = rows;
    }

    public State State
    {
        get
        {
            if (IsInvalid())
            {
                return State.Invalid;
            }

            if (IsDraw())
            {
                return State.Draw;
            }

            if (IsWin())
            {
                return State.Win;
            }

            return State.Ongoing;
        }
    }

    private bool IsInvalid()
    {
        if (_rows.Length != 3)
        {
            return true;
        }

        for (var i = 0; i < _rows.Length; i++)
        {
            if (_rows[i].Length != 3)
            {
                return true;
            }

            for (var j = 0; j < _rows[i].Length; j++)
            {
                if (_rows[i][j] != ' ' && _rows[i][j] != 'X' && _rows[i][j] != 'O')
                {
                    return true;
                }
            }
        }

        if (IsWin())
        {
            return true;
        }

        if (IsDraw())
        {
            return true;
        }

        return false;
    }

    private bool IsDraw()
    {
        for (var i = 0; i < _rows.Length; i++)
        {
            for (var j = 0; j < _rows[i].Length; j++)
            {
                if (_rows[i][j] == ' ')
                {
                    return false;
                }
            }
        }

        return true;
    }

    private bool IsWin()
    {
        for (var i = 0; i < _rows.Length; i++)
        {
            if (_rows[i][0] == _rows[i][1] && _rows[i][1] == _rows[i][2] && _rows[i][0] != ' ')
            {
                return true;
            }
        }

        for (var i = 0; i < _rows[0].Length; i++)
        {
            if (_rows[0][i] == _rows[1][i] && _rows[1][i] == _rows[2][i] && _rows[0][i] != ' ')
            {
                return true;
            }
        }

        if (_rows[0][0] == _rows[1][1] && _rows[1][1] == _rows[2][2] && _rows[0][0] != ' ')
        {
            return true;
        }

        if (_rows[0][2] == _rows[1][1] && _rows[1][1] == _rows[2][0] && _rows[0][2] != ' ')
        {
            return true;
        }

        return false;
    }
}