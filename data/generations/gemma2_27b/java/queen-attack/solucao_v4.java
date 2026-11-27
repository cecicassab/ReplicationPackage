class QueenAttackCalculator {

    QueenAttackCalculator(Queen queen1, Queen queen2) {
        this.queen1 = queen1;
        this.queen2 = queen2;
    }

    boolean canQueensAttackOneAnother() {
        if (queen1.row == queen2.row || queen1.column == queen2.column) {
            return true;
        }
        return Math.abs(queen1.row - queen2.row) == Math.abs(queen1.column - queen2.column);
    }

    private Queen queen1;
    private Queen queen2;

}

class Queen {
    int row;
    int column;

    Queen(int row, int column) {
        this.row = row;
        this.column = column;
    }
}