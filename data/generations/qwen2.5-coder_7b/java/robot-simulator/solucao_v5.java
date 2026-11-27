enum Orientation {
    NORTH, EAST, SOUTH, WEST
}

class GridPosition {
    int x, y;

    GridPosition(int x, int y) {
        this.x = x;
        this.y = y;
    }

    GridPosition move(Orientation orientation) {
        switch (orientation) {
            case NORTH: return new GridPosition(x, y + 1);
            case EAST: return new GridPosition(x + 1, y);
            case SOUTH: return new GridPosition(x, y - 1);
            case WEST: return new GridPosition(x - 1, y);
            default: throw new IllegalArgumentException("Invalid orientation");
        }
    }
}

class Robot {
    private GridPosition position;
    private Orientation orientation;

    Robot(GridPosition initialPosition, Orientation initialOrientation) {
        this.position = initialPosition;
        this.orientation = initialOrientation;
    }

    GridPosition getGridPosition() {
        return position;
    }

    Orientation getOrientation() {
        return orientation;
    }

    void advance() {
        position = position.move(orientation);
    }

    void turnLeft() {
        switch (orientation) {
            case NORTH: orientation = Orientation.WEST; break;
            case EAST: orientation = Orientation.NORTH; break;
            case SOUTH: orientation = Orientation.EAST; break;
            case WEST: orientation = Orientation.SOUTH; break;
        }
    }

    void turnRight() {
        switch (orientation) {
            case NORTH: orientation = Orientation.EAST; break;
            case EAST: orientation = Orientation.SOUTH; break;
            case SOUTH: orientation = Orientation.WEST; break;
            case WEST: orientation = Orientation.NORTH; break;
        }
    }

    void simulate(String instructions) {
        for (char instruction : instructions.toCharArray()) {
            switch (instruction) {
                case 'R': turnRight(); break;
                case 'L': turnLeft(); break;
                case 'A': advance(); break;
                default: throw new IllegalArgumentException("Invalid instruction");
            }
        }
    }
}