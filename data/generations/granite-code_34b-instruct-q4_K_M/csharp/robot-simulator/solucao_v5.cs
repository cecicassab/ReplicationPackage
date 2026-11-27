using System;

namespace RobotSimulator
{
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
                    case 'L':
                        _direction = (Direction)(((_direction - 1) + 4) % 4);
                        break;
                    case 'R':
                        _direction = (Direction)(((_direction + 1) + 4) % 4);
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
}