class QueenAttackCalculator {

    private Queen queen1;
    private Queen queen2;

    QueenAttackCalculator(Queen queen1, Queen queen2) {
        this.queen1 = queen1;
        this.queen2 = queen2;
    }

    boolean canQueensAttackOneAnother() {
        return queen1.getRow() == queen2.getRow() ||
               queen1.getColumn() == queen2.getColumn() ||
               Math.abs(queen1.getRow() - queen2.getRow()) == Math.abs(queen1.getColumn() - queen2.getColumn());
    }

    private static class Queen {
        private int row;
        private int column;

        Queen(int row, int column) {
            this.row = row;
            this.column = column;
        }

        int getRow() {
            return row;
        }

        int getColumn() {
            return column;
        }
    }
}