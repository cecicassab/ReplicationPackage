class Connect {

    private final String[] board;
    private final int width;
    private final int height;

    public Connect(String[] board) {
        this.board = board;
        this.width = board[0].length();
        this.height = board.length;
    }

    public Winner computeWinner() {
        for (int y = 0; y < height; y++) {
            if (isWinner(y, 0, 1)) {
                return Winner.O;
            }
            if (isWinner(y, width - 1, -1)) {
                return Winner.X;
            }
        }
        for (int x = 0; x < width; x++) {
            if (isWinner(0, x, width)) {
                return Winner.O;
            }
            if (isWinner(height - 1, x, -width)) {
                return Winner.X;
            }
        }
        return Winner.NONE;
    }

    private boolean isWinner(int y, int x, int dx) {
        char stone = board[y].charAt(x);
        if (stone == '.') {
            return false;
        }
        while (x >= 0 && x < width && y >= 0 && y < height) {
            if (board[y].charAt(x) != stone) {
                return false;
            }
            x += dx;
            y += dx > 0 ? 1 : -1;
        }
        return true;
    }
}

enum Winner {
    O,
    X,
    NONE
}