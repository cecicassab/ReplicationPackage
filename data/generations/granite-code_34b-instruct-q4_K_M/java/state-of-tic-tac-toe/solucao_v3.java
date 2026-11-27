class StateOfTicTacToe {
    public GameState determineState(String[] board) {
        if (board.length != 3 ||
            board[0].length() != 3 ||
            board[1].length() != 3 ||
            board[2].length() != 3) {
            throw new IllegalArgumentException("Invalid board size");
        }

        int xCount = 0;
        int oCount = 0;
        for (String row : board) {
            for (char c : row.toCharArray()) {
                if (c == 'X') {
                    xCount++;
                } else if (c == 'O') {
                    oCount++;
                }
            }
        }

        if (xCount < oCount || xCount - oCount > 1) {
            throw new IllegalArgumentException("Invalid number of X's and O's");
        }

        boolean hasXWin = hasWin('X', board);
        boolean hasOWin = hasWin('O', board);
        if (hasXWin && hasOWin) {
            throw new IllegalArgumentException("Both X and O have won");
        }

        if (hasXWin) {
            return GameState.X_WINS;
        } else if (hasOWin) {
            return GameState.O_WINS;
        } else if (xCount + oCount == 9) {
            return GameState.DRAW;
        } else {
            return GameState.ONGOING;
        }
    }

    private boolean hasWin(char player, String[] board) {
        for (int i = 0; i < 3; i++) {
            if (board[i].charAt(0) == player &&
                board[i].charAt(1) == player &&
                board[i].charAt(2) == player) {
                return true;
            }
            if (board[0].charAt(i) == player &&
                board[1].charAt(i) == player &&
                board[2].charAt(i) == player) {
                return true;
            }
        }
        if (board[0].charAt(0) == player &&
            board[1].charAt(1) == player &&
            board[2].charAt(2) == player) {
            return true;
        }
        if (board[0].charAt(2) == player &&
            board[1].charAt(1) == player &&
            board[2].charAt(0) == player) {
            return true;
        }
        return false;
    }
}

enum GameState {
    ONGOING,
    DRAW,
    X_WINS,
    O_WINS
}