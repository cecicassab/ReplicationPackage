public enum Direction
{
    North,
    East,
    South,
    West
}

public class RobotSimulator
{
    private static readonly Direction[] Directions = { Direction.North, Direction.East, Direction.South, Direction.West };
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
        foreach (char c in instructions)
        {
            switch (c)
            {
                case 'R':
                    int currentIndex = Array.IndexOf(Directions, _direction);
                    currentIndex = (currentIndex + 1) % 4;
                    _direction = Directions[currentIndex];
                    break;
                case 'L':
                    currentIndex = Array.IndexOf(Directions, _direction);
                    currentIndex = (currentIndex - 1 + 4) % 4;
                    _direction = Directions[currentIndex];
                    break;
                case 'A':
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
                    break;
            }
        }
    }
}