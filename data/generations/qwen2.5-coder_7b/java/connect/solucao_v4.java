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
        boolean playerOConnected = checkConnection('O');
        boolean playerXConnected = checkConnection('X');

        if (playerOConnected) {
            return Winner.O;
        } else if (playerXConnected) {
            return Winner.X;
        } else {
            return Winner.NONE;
        }
    }

    private boolean checkConnection(char player) {
        boolean[] visited = new boolean[height * width];
        for (int i = 0; i < width; i++) {
            if (player == 'O' && board[0].charAt(i) == player && dfs(0, i, player, visited)) {
                return true;
            }
            if (player == 'X' && board[i].charAt(0) == player && dfs(i, 0, player, visited)) {
                return true;
            }
        }
        return false;
    }

    private boolean dfs(int row, int col, char player, boolean[] visited) {
        if (row < 0 || row >= height || col < 0 || col >= width || board[row].charAt(col) != player || visited[row * width + col]) {
            return false;
        }
        visited[row * width + col] = true;
        if ((player == 'O' && row == height - 1) || (player == 'X' && col == width - 1)) {
            return true;
        }
        return dfs(row - 1, col, player, visited) ||
               dfs(row + 1, col, player, visited) ||
               dfs(row, col - 1, player, visited) ||
               dfs(row, col + 1, player, visited) ||
               dfs(row - 1, col + 1, player, visited) ||
               dfs(row + 1, col - 1, player, visited);
    }
}

enum Winner {
    O, X, NONE
}