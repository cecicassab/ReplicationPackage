class Connect {

    private final String[] board;
    private final int width;
    private final int height;

    public Connect(String[] board) {
        this.board = board;
        this.width = board[0].split(" ").length;
        this.height = board.length;
    }

    public Winner computeWinner() {
        for (int y = 0; y < height; y++) {
            for (int x = 0; x < width; x++) {
                if (board[y].charAt(x * 2) == 'X') {
                    if (isWinner(x, y, 'X')) {
                        return new Winner('X');
                    }
                } else if (board[y].charAt(x * 2) == 'O') {
                    if (isWinner(x, y, 'O')) {
                        return new Winner('O');
                    }
                }
            }
        }
        return new Winner();
    }

    private boolean isWinner(int x, int y, char player) {
        return isWinnerInRow(x, y, player) || isWinnerInColumn(x, y, player);
    }

    private boolean isWinnerInRow(int x, int y, char player) {
        int count = 1;
        for (int i = x - 1; i >= 0; i--) {
            if (board[y].charAt(i * 2) == player) {
                count++;
            } else {
                break;
            }
        }
        for (int i = x + 1; i < width; i++) {
            if (board[y].charAt(i * 2) == player) {
                count++;
            } else {
                break;
            }
        }
        return count == 4;
    }

    private boolean isWinnerInColumn(int x, int y, char player) {
        int count = 1;
        for (int i = y - 1; i >= 0; i--) {
            if (board[i].charAt(x * 2) == player) {
                count++;
            } else {
                break;
            }
        }
        for (int i = y + 1; i < height; i++) {
            if (board[i].charAt(x * 2) == player) {
                count++;
            } else {
                break;
            }
        }
        return count == 4;
    }
}

class Winner {
    private final char winner;

    public Winner() {
        this.winner = 0;
    }

    public Winner(char winner) {
        this.winner = winner;
    }

    public char getWinner() {
        return winner;
    }
}