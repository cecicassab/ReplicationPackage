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
        orientation = Orientation.values()[(orientation.ordinal() - 1 + Orientation.values().length) % Orientation.values().length];
    }

    void turnRight() {
        orientation = Orientation.values()[(orientation.ordinal() + 1) % Orientation.values().length];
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

enum Orientation {
    NORTH, EAST, SOUTH, WEST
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