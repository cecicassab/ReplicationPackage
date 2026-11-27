class StateOfTicTacToe {
    public GameState determineState(String[] board) {
        if (!isValidBoard(board)) {
            throw new IllegalArgumentException("Invalid Tic-Tac-Toe board");
        }

        if (hasWon(board, 'X')) {
            return GameState.WIN;
        }

        if (hasWon(board, 'O')) {
            return GameState.WIN;
        }

        for (String row : board) {
            for (char cell : row.toCharArray()) {
                if (cell == ' ') {
                    return GameState.ONGOING;
                }
            }
        }

        return GameState.DRAW;
    }

    private boolean isValidBoard(String[] board) {
        int xCount = 0;
        int oCount = 0;
        for (String row : board) {
            if (row.length() != 3) {
                return false;
            }
            for (char cell : row.toCharArray()) {
                if (cell != 'X' && cell != 'O' && cell != ' ') {
                    return false;
                }
                if (cell == 'X') {
                    xCount++;
                } else if (cell == 'O') {
                    oCount++;
                }
            }
        }
        return (xCount == oCount || xCount == oCount + 1) && !hasWon(board, 'O') && !hasWon(board, 'X');
    }

    private boolean hasWon(String[] board, char player) {
        // Check rows
        for (String row : board) {
            if (row.equals(String.valueOf(player).repeat(3))) {
                return true;
            }
        }

        // Check columns
        for (int col = 0; col < 3; col++) {
            if (board[0].charAt(col) == player &&
                board[1].charAt(col) == player &&
                board[2].charAt(col) == player) {
                return true;
            }
        }

        // Check diagonals
        if ((board[0].charAt(0) == player && board[1].charAt(1) == player && board[2].charAt(2) == player) ||
            (board[0].charAt(2) == player && board[1].charAt(1) == player && board[2].charAt(0) == player)) {
            return true;
        }

        return false;
    }
}

enum GameState {
    ONGOING,
    DRAW,
    WIN
}