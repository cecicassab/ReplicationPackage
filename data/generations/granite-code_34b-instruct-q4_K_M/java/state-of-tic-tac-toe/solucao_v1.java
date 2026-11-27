class StateOfTicTacToe {
    public GameState determineState(String[] board) {
        if (board.length != 3 || board[0].length() != 3 || board[1].length() != 3 || board[2].length() != 3) {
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
        char currentPlayer = xCount > oCount ? 'O' : 'X';
        for (String row : board) {
            for (char c : row.toCharArray()) {
                if (c != ' ' && c != currentPlayer) {
                    throw new IllegalArgumentException("Invalid turn order");
                }
            }
        }
        char winningPlayer = getWinningPlayer(board);
        if (winningPlayer != ' ') {
            if (winningPlayer == currentPlayer) {
                throw new IllegalArgumentException("Game ended in a win");
            } else {
                return GameState.WIN;
            }
        }
        if (xCount + oCount == 9) {
            return GameState.DRAW;
        }
        return GameState.ONGOING;
    }

    private char getWinningPlayer(String[] board) {
        for (int i = 0; i < 3; i++) {
            if (board[i].charAt(0) == board[i].charAt(1) && board[i].charAt(1) == board[i].charAt(2) && board[i].charAt(0) != ' ') {
                return board[i].charAt(0);
            }
            if (board[0].charAt(i) == board[1].charAt(i) && board[1].charAt(i) == board[2].charAt(i) && board[0].charAt(i) != ' ') {
                return board[0].charAt(i);
            }
        }
        if (board[0].charAt(0) == board[1].charAt(1) && board[1].charAt(1) == board[2].charAt(2) && board[0].charAt(0) != ' ') {
            return board[0].charAt(0);
        }
        if (board[0].charAt(2) == board[1].charAt(1) && board[1].charAt(1) == board[2].charAt(0) && board[0].charAt(2) != ' ') {
            return board[0].charAt(2);
        }
        return ' ';
    }
}

enum GameState {
    ONGOING, DRAW, WIN
}