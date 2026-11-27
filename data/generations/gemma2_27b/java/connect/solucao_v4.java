class Connect {

    private String[] board;
    private int width;
    private int height;

    public Connect(String[] board) {
        this.board = board;
        this.height = board.length;
        this.width = board[0].split(" ").length;
    }

    public Winner computeWinner() {
        // Check for horizontal connections for 'O'
        for (int i = 0; i < height; i++) {
            for (int j = 0; j < width; j++) {
                if (board[i].charAt(j * 2) == 'O') {
                    if (checkHorizontalConnection('O', i, j)) {
                        return Winner.O;
                    }
                }
            }
        }

        // Check for vertical connections for 'X'
        for (int i = 0; i < width; i++) {
            for (int j = 0; j < height; j++) {
                if (board[j].charAt(i * 2) == 'X') {
                    if (checkVerticalConnection('X', i, j)) {
                        return Winner.X;
                    }
                }
            }
        }

        return Winner.NONE;
    }

    private boolean checkHorizontalConnection(char player, int row, int col) {
        int count = 1;
        int i = col + 1;
        while (i < width && board[row].charAt(i * 2) == player) {
            count++;
            i++;
        }
        return count >= height;
    }

    private boolean checkVerticalConnection(char player, int col, int row) {
        int count = 1;
        int i = row + 1;
        while (i < height && board[i].charAt(col * 2) == player) {
            count++;
            i++;
        }
        return count >= width;
    }
}

enum Winner {
    O, X, NONE
}