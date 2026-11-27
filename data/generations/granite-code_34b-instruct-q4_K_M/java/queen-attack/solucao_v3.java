class QueenAttackCalculator {

    private final int x1;
    private final int y1;
    private final int x2;
    private final int y2;

    QueenAttackCalculator(Queen queen1, Queen queen2) {
        this.x1 = queen1.column();
        this.y1 = queen1.row();
        this.x2 = queen2.column();
        this.y2 = queen2.row();
    }

    boolean canQueensAttackOneAnother() {
        return x1 == x2 || y1 == y2 || Math.abs(x1 - x2) == Math.abs(y1 - y2);
    }

}