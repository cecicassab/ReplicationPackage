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
        this.currentDirection = direction;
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
            if (c == 'R' || c == 'L')
            {
                int currentIndex = (int)currentDirection;
                if (c == 'R')
                {
                    currentIndex = (currentIndex + 1) % 4;
                }
                else
                {
                    currentIndex = (currentIndex - 1 + 4) % 4;
                }
                currentDirection = (Direction)currentIndex;
            }
            else if (c == 'A')
            {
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
            }
        }
    }
}