class Connect {

    private final char[][] board;
    private final int rows;
    private final int cols;

    public Connect(String[] board) {
        this.rows = board.length;
        this.cols = board[0].length();
        this.board = new char[rows][cols];
        for (int i = 0; i < rows; i++) {
            for (int j = 0; j < cols; j++) {
                this.board[i][j] = board[i].charAt(j);
            }
        }
    }

    public Winner computeWinner() {
        boolean oWins = hasPath('O', 0, rows - 1, new boolean[rows][cols]);
        boolean xWins = hasPath('X', 0, cols - 1, new boolean[rows][cols]);
        if (oWins) {
            return Winner.O;
        } else if (xWins) {
            return Winner.X;
        } else {
            return Winner.NONE;
        }
    }

    private boolean hasPath(char player, int start, int end, boolean[][] visited) {
        for (int i = 0; i <= end; i++) {
            if (board[start][i] == player && !visited[start][i]) {
                if (dfs(player, start, i, end, visited)) {
                    return true;
                }
            }
        }
        return false;
    }

    private boolean dfs(char player, int row, int col, int end, boolean[][] visited) {
        if (row < 0 || row >= rows || col < 0 || col >= cols || visited[row][col] || board[row][col] != player) {
            return false;
        }
        if (row == end || col == end) {
            return true;
        }
        visited[row][col] = true;
        int[] rowDirections = {-1, -1, 0, 1, 1, 0};
        int[] colDirections = {0, 1, 1, 0, -1, -1};
        for (int d = 0; d < 6; d++) {
            if (dfs(player, row + rowDirections[d], col + colDirections[d], end, visited)) {
                return true;
            }
        }
        return false;
    }

    public enum Winner {
        O, X, NONE
    }
}