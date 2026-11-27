public enum Direction
{
    North,
    East,
    South,
    West
}

public class RobotSimulator
{
    private int x;
    private int y;
    private int directionIndex;

    private static readonly (int dx, int dy)[] directionDeltas = new (int, int)[]
    {
        (0, 1), // North
        (1, 0), // East
        (0, -1), // South
        (-1, 0) // West
    };

    public RobotSimulator(Direction direction, int x, int y)
    {
        this.directionIndex = (int)direction;
        this.x = x;
        this.y = y;
    }

    public Direction Direction
    {
        get
        {
            return (Direction)directionIndex;
        }
    }

    public int X
    {
        get
        {
            return x;
        }
    }

    public int Y
    {
        get
        {
            return y;
        }
    }

    public void Move(string instructions)
    {
        foreach (char c in instructions)
        {
            switch (c)
            {
                case 'R':
                    directionIndex = (directionIndex + 1) % 4;
                    break;
                case 'L':
                    directionIndex = (directionIndex - 1 + 4) % 4;
                    break;
                case 'A':
                    var delta = directionDeltas[directionIndex];
                    x += delta.dx;
                    y += delta.dy;
                    break;
            }
        }
    }
}