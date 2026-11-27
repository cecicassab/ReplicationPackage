class Robot {

    private final GridPosition position;
    private final Orientation orientation;

    public Robot(GridPosition position, Orientation orientation) {
        this.position = position;
        this.orientation = orientation;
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
                this.position.setY(this.position.getY() + 1);
                break;
            case EAST:
                this.position.setX(this.position.getX() + 1);
                break;
            case SOUTH:
                this.position.setY(this.position.getY() - 1);
                break;
            case WEST:
                this.position.setX(this.position.getX() - 1);
                break;
        }
    }

    public void turnLeft() {
        this.orientation.turnLeft();
    }

    public void turnRight() {
        this.orientation.turnRight();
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