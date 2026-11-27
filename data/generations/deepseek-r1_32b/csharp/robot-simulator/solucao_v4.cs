public enum Direction
{
    North,
    East,
    South,
    West
}

public class RobotSimulator
{
    private Direction currentDirection;
    private int x;
    private int y;

    public RobotSimulator(Direction direction, int x, int y)
    {
        currentDirection = direction;
        this.x = x;
        this.y = y;
    }

    public Direction Direction
    {
        get { return currentDirection; }
    }

    public int X
    {
        get { return x; }
    }

    public int Y
    {
        get { return y; }
    }

    public void Move(string instructions)
    {
        foreach (char c in instructions)
        {
            switch (c)
            {
                case 'R':
                    currentDirection = TurnRight(currentDirection);
                    break;
                case 'L':
                    currentDirection = TurnLeft(currentDirection);
                    break;
                case 'A':
                    switch (currentDirection)
                    {
                        case Direction.North:
                            y++;
                            break;
                        case Direction.East:
                            x++;
                            break;
                        case Direction.South:
                            y--;
                            break;
                        case Direction.West:
                            x--;
                            break;
                    }
                    break;
            }
        }
    }

    private Direction TurnRight(Direction current)
    {
        switch (current)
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
                throw new ArgumentException("Invalid direction");
        }
    }

    private Direction TurnLeft(Direction current)
    {
        switch (current)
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
                throw new ArgumentException("Invalid direction");
        }
    }
}