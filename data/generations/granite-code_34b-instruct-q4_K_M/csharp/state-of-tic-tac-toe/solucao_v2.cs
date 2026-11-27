public class TicTacToe
{
    private string[] _rows;

    public TicTacToe(string[] rows)
    {
        _rows = rows;
    }

    public State State
    {
        get
        {
            if (!IsValid())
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

    private bool IsValid()
    {
        if (_rows.Length != 3)
        {
            return false;
        }

        foreach (var row in _rows)
        {
            if (row.Length != 3)
            {
                return false;
            }

            if (!row.All(c => c == ' ' || c == 'X' || c == 'O'))
            {
                return false;
            }
        }

        return true;
    }

    private bool IsDraw()
    {
        return _rows.All(row => row == " X" || row == "O ") && _rows.All(row => row != "   ");
    }

    private bool IsWin()
    {
        var winningCombinations = new[]
        {
            "XXX",
            "OOO",
            " X ",
            " O ",
            " XO",
            " OX",
            "XX ",
            " OO ",
            " XO",
            " OX",
            " X ",
            " O ",
            "XXO",
            " OXX",
            " XO",
            " OX",
            " X ",
            " O ",
            "XXO",
            " OXX",
            " XO",
            " OX",
            " X ",
            " O ",
            "XXO",
            " OXX",
            " XO",
            " OX",
            " X ",
            " O ",
            "XXO",
            " OXX",
            " XO",
            " OX",
            " X ",
            " O "
        };

        foreach (var combination in winningCombinations)
        {
            if (_rows[0].Contains(combination) || _rows[1].Contains(combination) || _rows[2].Contains(combination))
            {
                return true;
            }
        }

        return false;
    }
}