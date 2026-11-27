import java.util.*;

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
        boolean[][] visited = new boolean[height][width];
        for (int row = 0; row < height; row++) {
            if (dfs(row, 0, 'O', visited)) {
                return true;
            }
        }
        return false;
    }

    private boolean hasPlayerXWon() {
        boolean[][] visited = new boolean[height][width];
        for (int col = 0; col < width; col++) {
            if (dfs(0, col, 'X', visited)) {
                return true;
            }
        }
        return false;
    }

    private boolean dfs(int row, int col, char player, boolean[][] visited) {
        if (row < 0 || row >= height || col < 0 || col >= width || visited[row][col] || board[row].charAt(col) != player) {
            return false;
        }
        visited[row][col] = true;

        if (player == 'O' && col == width - 1) {
            return true;
        }
        if (player == 'X' && row == height - 1) {
            return true;
        }

        int[] rowDirections = {-1, -1, 0, 1, 1, 0};
        int[] colDirections = {0, 1, 1, 0, -1, -1};

        for (int i = 0; i < 6; i++) {
            int newRow = row + rowDirections[i];
            int newCol = col + colDirections[i];
            if (dfs(newRow, newCol, player, visited)) {
                return true;
            }
        }

        return false;
    }
}

enum Winner {
    O, X, NONE
}