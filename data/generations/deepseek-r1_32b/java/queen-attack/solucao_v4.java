class QueenAttackCalculator {

    private Queen queen1;
    private Queen queen2;

    QueenAttackCalculator(Queen queen1, Queen queen2) {
        this.queen1 = queen1;
        this.queen2 = queen2;
    }

    boolean canQueensAttackOneAnother() {
        int r1 = queen1.getRow();
        int c1 = queen1.getColumn();
        int r2 = queen2.getRow();
        int c2 = queen2.getColumn();
        return (r1 == r2) || (c1 == c2) || (Math.abs(r1 - r2) == Math.abs(c1 - c2));
    }
}