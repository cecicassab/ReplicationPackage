class Robot {

    private GridPosition position;
    private Orientation orientation;

    public Robot(GridPosition initialPosition, Orientation initialOrientation) {
        this.position = initialPosition;
        this.orientation = initialOrientation;
    }

    public GridPosition getGridPosition() {
        return this.position;
    }

    public Orientation getOrientation() {
        return this.orientation;
    }

    public void advance() {
        switch (this.orientation) {
            case NORTH:
                this.position = new GridPosition(this.position.getX(), this.position.getY() + 1);
                break;
            case EAST:
                this.position = new GridPosition(this.position.getX() + 1, this.position.getY());
                break;
            case SOUTH:
                this.position = new GridPosition(this.position.getX(), this.position.getY() - 1);
                break;
            case WEST:
                this.position = new GridPosition(this.position.getX() - 1, this.position.getY());
                break;
        }
    }

    public void turnLeft() {
        this.orientation = this.orientation.getLeftOrientation();
    }

    public void turnRight() {
        this.orientation = this.orientation.getRightOrientation();
    }

    public void simulate(String instructions) {
        for (char instruction : instructions.toCharArray()) {
            switch (instruction) {
                case 'L':
                    this.turnLeft();
                    break;
                case 'R':
                    this.turnRight();
                    break;
                case 'A':
                    this.advance();
                    break;
            }
        }
    }

}