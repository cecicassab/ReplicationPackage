public GameState determineState(String[] board) {
    if (board.length != 3 || board[0].length() != 3 || board[1].length() != 3 || board[2].length() != 3) {
        throw new IllegalArgumentException("Invalid board dimensions");
    }

    int xCount = 0;
    int oCount = 0;
    for (String row : board) {
        for (char cell : row.toCharArray()) {
            if (cell == 'X') {
                xCount++;
            } else if (cell == 'O') {
                oCount++;
            } else if (cell != ' ') {
                throw new IllegalArgumentException("Invalid character on board");
            }
        }
    }

    if (xCount < oCount || xCount - oCount > 1) {
        throw new IllegalArgumentException("Invalid turn order");
    }

    if (checkWin(board, 'X') && checkWin(board, 'O')) {
        throw new IllegalArgumentException("Invalid board state");
    }

    if (checkWin(board, 'X')) {
        return GameState.WIN_X;
    } else if (checkWin(board, 'O')) {
        return GameState.WIN_O;
    } else if (xCount + oCount == 9) {
        return GameState.DRAW;
    } else {
        return GameState.ONGOING;
    }
}

private boolean checkWin(String[] board, char player) {
    // Check rows
    for (String row : board) {
        if (row.charAt(0) == player && row.charAt(1) == player && row.charAt(2) == player) {
            return true;
        }
    }

    // Check columns
    for (int i = 0; i < 3; i++) {
        if (board[0].charAt(i) == player && board[1].charAt(i) == player && board[2].charAt(i) == player) {
            return true;
        }
    }

    // Check diagonals
    if (board[0].charAt(0) == player && board[1].charAt(1) == player && board[2].charAt(2) == player) {
        return true;
    }
    if (board[0].charAt(2) == player && board[1].charAt(1) == player && board[2].charAt(0) == player) {
        return true;
    }

    return false;
}

enum GameState {
    ONGOING,
    DRAW,
    WIN_X,
    WIN_O
}