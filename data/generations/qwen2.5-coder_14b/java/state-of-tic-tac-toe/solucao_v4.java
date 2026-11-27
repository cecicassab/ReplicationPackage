class StateOfTicTacToe {
    public GameState determineState(String[] board) {
        if (board.length != 3 || board[0].length() != 3 || board[1].length() != 3 || board[2].length() != 3) {
            throw new IllegalArgumentException("Invalid board size");
        }

        int xCount = 0, oCount = 0;
        for (int i = 0; i < 3; i++) {
            for (int j = 0; j < 3; j++) {
                char cell = board[i].charAt(j);
                if (cell == 'X') {
                    xCount++;
                } else if (cell == 'O') {
                    oCount++;
                } else if (cell != ' ') {
                    throw new IllegalArgumentException("Invalid character in board");
                }
            }
        }

        if (xCount < oCount || xCount > oCount + 1) {
            throw new IllegalArgumentException("Invalid turn order");
        }

        if (checkWin(board, 'X')) {
            if (checkWin(board, 'O')) {
                throw new IllegalArgumentException("Invalid board state");
            }
            return GameState.WIN;
        }

        if (checkWin(board, 'O')) {
            return GameState.WIN;
        }

        if (xCount + oCount == 9) {
            return GameState.DRAW;
        }

        return GameState.ONGOING;
    }

    private boolean checkWin(String[] board, char player) {
        for (int i = 0; i < 3; i++) {
            if (board[i].charAt(0) == player && board[i].charAt(1) == player && board[i].charAt(2) == player) {
                return true;
            }
            if (board[0].charAt(i) == player && board[1].charAt(i) == player && board[2].charAt(i) == player) {
                return true;
            }
        }
        if (board[0].charAt(0) == player && board[1].charAt(1) == player && board[2].charAt(2) == player) {
            return true;
        }
        if (board[0].charAt(2) == player && board[1].charAt(1) == player && board[2].charAt(0) == player) {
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