class Robot {

    private GridPosition gridPosition;
    private Orientation orientation;

    Robot(GridPosition initialPosition, Orientation initialOrientation) {
        this.gridPosition = initialPosition;
        this.orientation = initialOrientation;
    }

    GridPosition getGridPosition() {
        return gridPosition;
    }

    Orientation getOrientation() {
        return orientation;
    }

    void advance() {
        switch (orientation) {
            case NORTH:
                gridPosition = new GridPosition(gridPosition.getX(), gridPosition.getY() + 1);
                break;
            case EAST:
                gridPosition = new GridPosition(gridPosition.getX() + 1, gridPosition.getY());
                break;
            case SOUTH:
                gridPosition = new GridPosition(gridPosition.getX(), gridPosition.getY() - 1);
                break;
            case WEST:
                gridPosition = new GridPosition(gridPosition.getX() - 1, gridPosition.getY());
                break;
        }
    }

    void turnLeft() {
        switch (orientation) {
            case NORTH:
                orientation = Orientation.WEST;
                break;
            case EAST:
                orientation = Orientation.NORTH;
                break;
            case SOUTH:
                orientation = Orientation.EAST;
                break;
            case WEST:
                orientation = Orientation.SOUTH;
                break;
        }
    }

    void turnRight() {
        switch (orientation) {
            case NORTH:
                orientation = Orientation.EAST;
                break;
            case EAST:
                orientation = Orientation.SOUTH;
                break;
            case SOUTH:
                orientation = Orientation.WEST;
                break;
            case WEST:
                orientation = Orientation.NORTH;
                break;
        }
    }

    void simulate(String instructions) {
        for (char instruction : instructions.toCharArray()) {
            switch (instruction) {
                case 'R':
                    turnRight();
                    break;
                case 'L':
                    turnLeft();
                    break;
                case 'A':
                    advance();
                    break;
            }
        }
    }
}

class GridPosition {
    private final int x;
    private final int y;

    GridPosition(int x, int y) {
        this.x = x;
        this.y = y;
    }

    int getX() {
        return x;
    }

    int getY() {
        return y;
    }
}

enum Orientation {
    NORTH, EAST, SOUTH, WEST
}