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
        get { return _direction; }
    }

    public int X
    {
        get { return _x; }
    }

    public int Y
    {
        get { return _y; }
    }

    public void Move(string instructions)
    {
        foreach (char instruction in instructions)
        {
            switch (instruction)
            {
                case 'R':
                    _direction = TurnRight(_direction);
                    break;
                case 'L':
                    _direction = TurnLeft(_direction);
                    break;
                case 'A':
                    Advance();
                    break;
            }
        }
    }

    private Direction TurnRight(Direction currentDirection)
    {
        switch (currentDirection)
        {
            case Direction.North:
                return Direction.East;
            case Direction.East:
                return Direction.South;
            case Direction.South:
                return Direction.West;
            case Direction.West:
                return Direction.North;
            default:
                throw new InvalidOperationException("Invalid direction");
        }
    }

    private Direction TurnLeft(Direction currentDirection)
    {
        switch (currentDirection)
        {
            case Direction.North:
                return Direction.West;
            case Direction.East:
                return Direction.North;
            case Direction.South:
                return Direction.East;
            case Direction.West:
                return Direction.South;
            default:
                throw new InvalidOperationException("Invalid direction");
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