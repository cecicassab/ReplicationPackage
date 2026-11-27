class StateOfTicTacToe {
    public GameState determineState(String[] board) {
        if (board == null || board.length != 3 || board[0].length() != 3 || board[1].length() != 3 || board[2].length() != 3) {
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

        for (int i = 0; i < 3; i++) {
            if (board[i].charAt(0) == board[i].charAt(1) && board[i].charAt(1) == board[i].charAt(2) && board[i].charAt(0) != ' ') {
                return new GameState(currentPlayer == board[i].charAt(0) ? GameState.Winner.CURRENT_PLAYER : GameState.Winner.OPPONENT, GameState.State.WIN);
            }
            if (board[0].charAt(i) == board[1].charAt(i) && board[1].charAt(i) == board[2].charAt(i) && board[0].charAt(i) != ' ') {
                return new GameState(currentPlayer == board[0].charAt(i) ? GameState.Winner.CURRENT_PLAYER : GameState.Winner.OPPONENT, GameState.State.WIN);
            }
        }

        if (board[0].charAt(0) == board[1].charAt(1) && board[1].charAt(1) == board[2].charAt(2) && board[0].charAt(0) != ' ') {
            return new GameState(currentPlayer == board[0].charAt(0) ? GameState.Winner.CURRENT_PLAYER : GameState.Winner.OPPONENT, GameState.State.WIN);
        }

        if (board[0].charAt(2) == board[1].charAt(1) && board[1].charAt(1) == board[2].charAt(0) && board[0].charAt(2) != ' ') {
            return new GameState(currentPlayer == board[0].charAt(2) ? GameState.Winner.CURRENT_PLAYER : GameState.Winner.OPPONENT, GameState.State.WIN);
        }

        if (xCount + oCount == 9) {
            return new GameState(GameState.Winner.NONE, GameState.State.DRAW);
        }

        return new GameState(GameState.Winner.NONE, GameState.State.ONGOING);
    }

    static class GameState {
        enum Winner {
            NONE,
            CURRENT_PLAYER,
            OPPONENT
        }

        enum State {
            ONGOING,
            DRAW,
            WIN
        }

        private final Winner winner;
        private final State state;

        public GameState(Winner winner, State state) {
            this.winner = winner;
            this.state = state;
        }

        public Winner getWinner() {
            return winner;
        }

        public State getState() {
            return state;
        }
    }
}