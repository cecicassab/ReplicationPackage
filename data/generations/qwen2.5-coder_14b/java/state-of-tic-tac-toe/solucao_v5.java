class StateOfTicTacToe {
    public GameState determineState(String[] board) {
        if (board == null || board.length != 3) {
            throw new IllegalArgumentException("Invalid board");
        }
        
        int xCount = 0;
        int oCount = 0;
        
        for (String row : board) {
            if (row == null || row.length() != 3) {
                throw new IllegalArgumentException("Invalid board");
            }
            for (char c : row.toCharArray()) {
                if (c == 'X') {
                    xCount++;
                } else if (c == 'O') {
                    oCount++;
                } else if (c != ' ') {
                    throw new IllegalArgumentException("Invalid board");
                }
            }
        }
        
        if (xCount < oCount || xCount > oCount + 1) {
            throw new IllegalArgumentException("Invalid turn order");
        }
        
        if (isWin(board, 'X')) {
            if (xCount != oCount + 1) {
                throw new IllegalArgumentException("Invalid turn order");
            }
            return GameState.WIN;
        }
        
        if (isWin(board, 'O')) {
            if (xCount != oCount) {
                throw new IllegalArgumentException("Invalid turn order");
            }
            return GameState.WIN;
        }
        
        if (xCount + oCount == 9) {
            return GameState.DRAW;
        }
        
        return GameState.ONGOING;
    }
    
    private boolean isWin(String[] board, char player) {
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