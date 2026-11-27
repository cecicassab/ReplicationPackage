class Connect {

    private String[] board;
    private char playerO = 'O';
    private char playerX = 'X';

    public Connect(String[] board) {
        this.board = board;
    }

    public Winner computeWinner() {
        if (hasPath(playerO)) {
            return Winner.PLAYER_O;
        } else if (hasPath(playerX)) {
            return Winner.PLAYER_X;
        } else {
            return Winner.NONE;
        }
    }

    private boolean hasPath(char player) {
        int rows = board.length;
        int cols = board[0].length();

        for (int i = 0; i < rows; i++) {
            for (int j = 0; j < cols; j++) {
                if (board[i].charAt(j) == player && dfs(i, j, player)) {
                    return true;
                }
            }
        }
        return false;
    }

    private boolean dfs(int row, int col, char player) {
        if (row < 0 || row >= board.length || col < 0 || col >= board[0].length() || board[row].charAt(col) != player) {
            return false;
        }

        // Mark the current cell as visited
        board[row] = board[row].substring(0, col) + '.' + board[row].substring(col + 1);

        // Check if we reached the opposite side
        if ((player == playerO && row == board.length - 1) || (player == playerX && col == board[0].length() - 1)) {
            return true;
        }

        // Explore adjacent cells
        return dfs(row + 1, col, player) || dfs(row - 1, col, player) || dfs(row, col + 1, player) || dfs(row, col - 1, player);
    }
}

enum Winner {
    PLAYER_O, PLAYER_X, NONE
}