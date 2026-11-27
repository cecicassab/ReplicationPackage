class StateOfTicTacToe {
    public GameState determineState(String[] board) {
        int xCount = 0;
        int oCount = 0;
        boolean xWins = false;
        boolean oWins = false;

        for (int i = 0; i < 3; i++) {
            for (char c : board[i].toCharArray()) {
                if (c == 'X') xCount++;
                if (c == 'O') oCount++;
            }
        }

        if (oCount > xCount || xCount > oCount + 1) {
            throw new IllegalArgumentException("Invalid board: wrong turn order.");
        }

        for (int i = 0; i < 3; i++) {
            if (board[i].equals("XXX")) xWins = true;
            if (board[i].equals("OOO")) oWins = true;
            if (board[0].charAt(i) == board[1].charAt(i) && board[1].charAt(i) == board[2].charAt(i)) {
                if (board[0].charAt(i) == 'X') xWins = true;
                if (board[0].charAt(i) == 'O') oWins = true;
            }
        }

        if (board[0].charAt(0) == board[1].charAt(1) && board[1].charAt(1) == board[2].charAt(2)) {
            if (board[0].charAt(0) == 'X') xWins = true;
            if (board[0].charAt(0) == 'O') oWins = true;
        }

        if (board[0].charAt(2) == board[1].charAt(1) && board[1].charAt(1) == board[2].charAt(0)) {
            if (board[0].charAt(2) == 'X') xWins = true;
            if (board[0].charAt(2) == 'O') oWins = true;
        }

        if (xWins && oWins) {
            throw new IllegalArgumentException("Invalid board: game was played after it already ended.");
        }

        if (xWins) return GameState.X_WINS;
        if (oWins) return GameState.O_WINS;
        if (xCount + oCount == 9) return GameState.DRAW;

        return GameState.ONGOING;
    }
}

enum GameState {
    ONGOING,
    DRAW,
    X_WINS,
    O_WINS
}