class QueenAttackCalculator {

    private final int queen1Column;
    private final int queen1Row;
    private final int queen2Column;
    private final int queen2Row;

    QueenAttackCalculator(Queen queen1, Queen queen2) {
        this.queen1Column = queen1.column();
        this.queen1Row = queen1.row();
        this.queen2Column = queen2.column();
        this.queen2Row = queen2.row();
    }

    boolean canQueensAttackOneAnother() {
        return queen1Column == queen2Column || queen1Row == queen2Row ||
                Math.abs(queen1Column - queen2Column) == Math.abs(queen1Row - queen2Row);
    }

}