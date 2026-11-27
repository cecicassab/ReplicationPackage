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
        // Check for horizontal win for 'O'
        for (int i = 0; i < height; i++) {
            for (int j = 0; j < width; j++) {
                if (board[i].charAt(j * 2) == 'O') {
                    if (checkHorizontalWin('O', i, j)) {
                        return Winner.O;
                    }
                }
            }
        }

        // Check for vertical win for 'X'
        for (int i = 0; i < height; i++) {
            for (int j = 0; j < width; j++) {
                if (board[i].charAt(j * 2) == 'X') {
                    if (checkVerticalWin('X', i, j)) {
                        return Winner.X;
                    }
                }
            }
        }

        return Winner.NONE;
    }

    private boolean checkHorizontalWin(char player, int row, int col) {
        int count = 0;
        for (int j = col; j < width; j++) {
            if (board[row].charAt(j * 2) == player) {
                count++;
            } else {
                break;
            }
        }
        return count == width;
    }

    private boolean checkVerticalWin(char player, int row, int col) {
        int count = 0;
        for (int i = row; i < height; i++) {
            if (board[i].charAt(col * 2) == player) {
                count++;
            } else {
                break;
            }
        }
        return count == height;
    }
}

enum Winner {
    O, X, NONE
}