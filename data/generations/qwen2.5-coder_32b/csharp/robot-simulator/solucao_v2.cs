public enum Direction
{
    North,
    East,
    South,
    West
}

public class RobotSimulator
{
    private Direction _direction;
    private int _x;
    private int _y;

    public RobotSimulator(Direction direction, int x, int y)
    {
        _direction = direction;
        _x = x;
        _y = y;
    }

    public Direction Direction
    {
        get
        {
            return _direction;
        }
    }

    public int X
    {
        get
        {
            return _x;
        }
    }

    public int Y
    {
        get
        {
            return _y;
        }
    }

    public void Move(string instructions)
    {
        foreach (char instruction in instructions)
        {
            switch (instruction)
            {
                case 'R':
                    TurnRight();
                    break;
                case 'L':
                    TurnLeft();
                    break;
                case 'A':
                    Advance();
                    break;
            }
        }
    }

    private void TurnRight()
    {
        switch (_direction)
        {
            case Direction.North:
                _direction = Direction.East;
                break;
            case Direction.East:
                _direction = Direction.South;
                break;
            case Direction.South:
                _direction = Direction.West;
                break;
            case Direction.West:
                _direction = Direction.North;
                break;
        }
    }

    private void TurnLeft()
    {
        switch (_direction)
        {
            case Direction.North:
                _direction = Direction.West;
                break;
            case Direction.West:
                _direction = Direction.South;
                break;
            case Direction.South:
                _direction = Direction.East;
                break;
            case Direction.East:
                _direction = Direction.North;
                break;
        }
    }

    private void Advance()
    {
        switch (_direction)
        {
            case Direction.North:
                _y++;
                break;
            case Direction.East:
                _x++;
                break;
            case Direction.South:
                _y--;
                break;
            case Direction.West:
                _x--;
                break;
        }
    }
}