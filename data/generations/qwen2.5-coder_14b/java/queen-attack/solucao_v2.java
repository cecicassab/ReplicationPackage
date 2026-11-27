class QueenAttackCalculator {

    private Queen queen1;
    private Queen queen2;

    QueenAttackCalculator(Queen queen1, Queen queen2) {
        this.queen1 = queen1;
        this.queen2 = queen2;
    }

    boolean canQueensAttackOneAnother() {
        return isSameRow() || isSameColumn() || isSameDiagonal();
    }

    private boolean isSameRow() {
        return queen1.getRow() == queen2.getRow();
    }

    private boolean isSameColumn() {
        return queen1.getColumn() == queen2.getColumn();
    }

    private boolean isSameDiagonal() {
        int rowDifference = Math.abs(queen1.getRow() - queen2.getRow());
        int columnDifference = Math.abs(queen1.getColumn() - queen2.getColumn());
        return rowDifference == columnDifference;
    }
}