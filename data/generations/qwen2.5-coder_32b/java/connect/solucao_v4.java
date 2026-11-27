class Connect {

    private final char[][] grid;
    private final int rows;
    private final int cols;

    public Connect(String[] board) {
        this.rows = board.length;
        this.cols = board[0].length();
        this.grid = new char[rows][cols];
        for (int i = 0; i < rows; i++) {
            for (int j = 0; j < cols; j++) {
                this.grid[i][j] = board[i].charAt(j);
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
            if (grid[start][i] == player && !visited[start][i]) {
                if (dfs(player, start, i, end, visited)) {
                    return true;
                }
            }
        }
        return false;
    }

    private boolean dfs(char player, int row, int col, int end, boolean[][] visited) {
        if ((row == end && player == 'O') || (col == end && player == 'X')) {
            return true;
        }
        visited[row][col] = true;
        int[] rowDirections = {-1, -1, 0, 1, 1, 0};
        int[] colDirections = {0, 1, 1, 0, -1, -1};
        for (int d = 0; d < 6; d++) {
            int newRow = row + rowDirections[d];
            int newCol = col + colDirections[d];
            if (isValid(newRow, newCol) && grid[newRow][newCol] == player && !visited[newRow][newCol]) {
                if (dfs(player, newRow, newCol, end, visited)) {
                    return true;
                }
            }
        }
        return false;
    }

    private boolean isValid(int row, int col) {
        return row >= 0 && row < rows && col >= 0 && col < cols;
    }

    public enum Winner {
        O, X, NONE
    }
}