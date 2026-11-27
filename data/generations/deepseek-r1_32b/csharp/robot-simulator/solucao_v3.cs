public enum Direction
{
    North,
    East,
    South,
    West
}

public class RobotSimulator
{
    private Direction direction;
    private int x;
    private int y;

    public RobotSimulator(Direction direction, int x, int y)
    {
        this.direction = direction;
        this.x = x;
        this.y = y;
    }

    public Direction Direction
    {
        get { return direction; }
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
                    int current = (int)direction;
                    current = (current + 1) % 4;
                    direction = (Direction)current;
                    break;
                case 'L':
                    current = (int)direction;
                    current = (current - 1 + 4) % 4;
                    direction = (Direction)current;
                    break;
                case 'A':
                    switch (direction)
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
}