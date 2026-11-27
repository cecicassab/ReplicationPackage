class Connect {

    private String[] board;
    private int width;
    private int height;

    public Connect(String[] board) {
        this.board = board;
        this.height = board.length;
        this.width = board[0].length();
    }

    public Winner computeWinner() {
        if (hasPlayerOWon()) {
            return Winner.O;
        } else if (hasPlayerXWon()) {
            return Winner.X;
        } else {
            return Winner.NONE;
        }
    }

    private boolean hasPlayerOWon() {
        boolean[] visited = new boolean[width];
        for (int i = 0; i < width; i++) {
            if (dfsO(0, i, visited)) {
                return true;
            }
        }
        return false;
    }

    private boolean hasPlayerXWon() {
        boolean[] visited = new boolean[height];
        for (int i = 0; i < height; i++) {
            if (dfsX(i, 0, visited)) {
                return true;
            }
        }
        return false;
    }

    private boolean dfsO(int row, int col, boolean[] visited) {
        if (row == height - 1) {
            return true;
        }
        if (col < 0 || col >= width || row >= height || visited[col] || board[row].charAt(col) != 'O') {
            return false;
        }
        visited[col] = true;
        return dfsO(row + 1, col, visited) ||
               dfsO(row + 1, col - 1, visited) ||
               dfsO(row, col - 1, visited) ||
               dfsO(row, col + 1, visited) ||
               dfsO(row + 1, col + 1, visited);
    }

    private boolean dfsX(int row, int col, boolean[] visited) {
        if (col == width - 1) {
            return true;
        }
        if (row < 0 || row >= height || col >= width || visited[row] || board[row].charAt(col) != 'X') {
            return false;
        }
        visited[row] = true;
        return dfsX(row, col + 1, visited) ||
               dfsX(row + 1, col, visited) ||
               dfsX(row + 1, col + 1, visited) ||
               dfsX(row - 1, col + 1, visited) ||
               dfsX(row - 1, col, visited);
    }
}

enum Winner {
    O, X, NONE
}