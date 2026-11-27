class QueenAttackCalculator {

    private int q1Col, q1Row, q2Col, q2Row;

    QueenAttackCalculator(Queen queen1, Queen queen2) {
        q1Col = queen1.getColumn();
        q1Row = queen1.getRow();
        q2Col = queen2.getColumn();
        q2Row = queen2.getRow();
    }

    boolean canQueensAttackOneAnother() {
        if (q1Row == q2Row) {
            return true;
        }
        if (q1Col == q2Col) {
            return true;
        }
        if (Math.abs(q1Col - q2Col) == Math.abs(q1Row - q2Row)) {
            return true;
        }
        return false;
    }
}