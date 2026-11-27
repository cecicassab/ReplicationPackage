class QueenAttackCalculator {

    private Queen queen1;
    private Queen queen2;

    QueenAttackCalculator(Queen queen1, Queen queen2) {
        this.queen1 = queen1;
        this.queen2 = queen2;
    }

    boolean canQueensAttackOneAnother() {
        int row1 = queen1.getRow();
        int col1 = queen1.getColumn();
        int row2 = queen2.getRow();
        int col2 = queen2.getColumn();

        if (row1 == row2) {
            return true;
        }

        if (col1 == col2) {
            return true;
        }

        if (Math.abs(row1 - row2) == Math.abs(col1 - col2)) {
            return true;
        }

        return false;
    }
}