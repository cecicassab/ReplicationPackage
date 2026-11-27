public GameState determineState(String[] board) {
    if (board.length != 3 || board[0].length() != 3 || board[1].length() != 3 || board[2].length() != 3) {
        throw new IllegalArgumentException("Invalid board dimensions");
    }

    int xCount = 0;
    int oCount = 0;
    for (String row : board) {
        for (char c : row.toCharArray()) {
            if (c == 'X') xCount++;
            else if (c == 'O') oCount++;
        }
    }

    if (xCount < oCount || xCount - oCount > 1) {
        throw new IllegalArgumentException("Invalid turn order");
    }

    if (checkWin(board, 'X') && xCount != oCount + 1) {
        throw new IllegalArgumentException("Game ended in a win but invalid turn order");
    }
    if (checkWin(board, 'O') && xCount != oCount) {
        throw new IllegalArgumentException("Game ended in a win but invalid turn order");
    }

    if (checkWin(board, 'X')) return GameState.WIN_X;
    if (checkWin(board, 'O')) return GameState.WIN_O;

    if (xCount + oCount == 9) return GameState.DRAW;
    else return GameState.ONGOING;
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