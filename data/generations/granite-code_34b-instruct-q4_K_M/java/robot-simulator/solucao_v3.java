class Robot {

    private GridPosition gridPosition;
    private Orientation orientation;

    public Robot(GridPosition initialPosition, Orientation initialOrientation) {
        this.gridPosition = initialPosition;
        this.orientation = initialOrientation;
    }

    public GridPosition getGridPosition() {
        return this.gridPosition;
    }

    public Orientation getOrientation() {
        return this.orientation;
    }

    public void advance() {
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

    public void turnLeft() {
        orientation = orientation.left();
    }

    public void turnRight() {
        orientation = orientation.right();
    }

    public void simulate(String instructions) {
        for (char instruction : instructions.toCharArray()) {
            switch (instruction) {
                case 'L':
                    turnLeft();
                    break;
                case 'R':
                    turnRight();
                    break;
                case 'A':
                    advance();
                    break;
            }
        }
    }

}