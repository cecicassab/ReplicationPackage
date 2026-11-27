public GameState determineState(String[] board) {
    if (board.length != 3 || board[0].length() != 3 || board[1].length() != 3 || board[2].length() != 3) {
        throw new IllegalArgumentException("Invalid board size");
    }

    int xCount = 0;
    int oCount = 0;
    boolean xWon = false;
    boolean oWon = false;

    for (int i = 0; i < 3; i++) {
        if (board[i].equals("XXX")) {
            xWon = true;
        } else if (board[i].equals("OOO")) {
            oWon = true;
        }
        if (board[0].charAt(i) == 'X' && board[1].charAt(i) == 'X' && board[2].charAt(i) == 'X') {
            xWon = true;
        } else if (board[0].charAt(i) == 'O' && board[1].charAt(i) == 'O' && board[2].charAt(i) == 'O') {
            oWon = true;
        }
    }

    if (board[0].charAt(0) == 'X' && board[1].charAt(1) == 'X' && board[2].charAt(2) == 'X') {
        xWon = true;
    } else if (board[0].charAt(0) == 'O' && board[1].charAt(1) == 'O' && board[2].charAt(2) == 'O') {
        oWon = true;
    }

    if (board[0].charAt(2) == 'X' && board[1].charAt(1) == 'X' && board[2].charAt(0) == 'X') {
        xWon = true;
    } else if (board[0].charAt(2) == 'O' && board[1].charAt(1) == 'O' && board[2].charAt(0) == 'O') {
        oWon = true;
    }

    for (int i = 0; i < 3; i++) {
        for (int j = 0; j < 3; j++) {
            if (board[i].charAt(j) == 'X') {
                xCount++;
            } else if (board[i].charAt(j) == 'O') {
                oCount++;
            }
        }
    }

    if (xCount < oCount || xCount - oCount > 1) {
        throw new IllegalArgumentException("Invalid turn order");
    }

    if (xWon && oWon) {
        throw new IllegalArgumentException("Invalid board state");
    }

    if (xWon) {
        return GameState.X_WON;
    } else if (oWon) {
        return GameState.O_WON;
    } else if (xCount + oCount == 9) {
        return GameState.DRAW;
    } else {
        return GameState.ONGOING;
    }
}