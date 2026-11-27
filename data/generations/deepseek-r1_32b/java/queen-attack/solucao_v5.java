class QueenAttackCalculator {

    private int col1, row1, col2, row2;

    QueenAttackCalculator(Queen queen1, Queen queen2) {
        this.col1 = queen1.getColumn();
        this.row1 = queen1.getRow();
        this.col2 = queen2.getColumn();
        this.row2 = queen2.getRow();
    }

    boolean canQueensAttackOneAnother() {
        return (col1 == col2) || (row1 == row2) || (Math.abs(col1 - col2) == Math.abs(row1 - row2));
    }
}