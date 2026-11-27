public class Robot {
    private GridPosition position;
    private Orientation currentOrientation;

    public Robot(GridPosition initialPosition, Orientation initialOrientation) {
        this.position = initialPosition;
        this.currentOrientation = initialOrientation;
    }

    public GridPosition getGridPosition() {
        return position;
    }

    public Orientation getOrientation() {
        return currentOrientation;
    }

    public void advance() {
        int x = position.getX();
        int y = position.getY();
        switch (currentOrientation) {
            case NORTH:
                position = new GridPosition(x, y + 1);
                break;
            case EAST:
                position = new GridPosition(x + 1, y);
                break;
            case SOUTH:
                position = new GridPosition(x, y - 1);
                break;
            case WEST:
                position = new GridPosition(x - 1, y);
                break;
        }
    }

    public void turnLeft() {
        currentOrientation = currentOrientation.turnLeft();
    }

    public void turnRight() {
        currentOrientation = currentOrientation.turnRight();
    }

    public void simulate(String instructions) {
        for (int i = 0; i < instructions.length(); i++) {
            char c = instructions.charAt(i);
            switch (c) {
                case 'A':
                    advance();
                    break;
                case 'L':
                    turnLeft();
                    break;
                case 'R':
                    turnRight();
                    break;
            }
        }
    }
}

enum Orientation {
    NORTH {
        @Override
        public Orientation turnLeft() {
            return WEST;
        }

        @Override
        public Orientation turnRight() {
            return EAST;
        }
    },
    EAST {
        @Override
        public Orientation turnLeft() {
            return NORTH;
        }

        @Override
        public Orientation turnRight() {
            return SOUTH;
        }
    },
    SOUTH {
        @Override
        public Orientation turnLeft() {
            return EAST;
        }

        @Override
        public Orientation turnRight() {
            return WEST;
        }
    },
    WEST {
        @Override
        public Orientation turnLeft() {
            return SOUTH;
        }

        @Override
        public Orientation turnRight() {
            return NORTH;
        }
    };

    public abstract Orientation turnLeft();
    public abstract Orientation turnRight();
}

class GridPosition {
    private int x;
    private int y;

    public GridPosition(int x, int y) {
        this.x = x;
        this.y = y;
    }

    public int getX() {
        return x;
    }

    public int getY() {
        return y;
    }
}