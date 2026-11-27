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
            if (board[row].charAt(0) == 'O' && dfs(row, 0, visited, 'O')) {
                return true;
            }
        }
        return false;
    }

    private boolean hasPlayerXWon() {
        boolean[][] visited = new boolean[height][width];
        for (int col = 0; col < width; col++) {
            if (board[0].charAt(col) == 'X' && dfs(0, col, visited, 'X')) {
                return true;
            }
        }
        return false;
    }

    private boolean dfs(int row, int col, boolean[][] visited, char player) {
        if (player == 'O' && col == width - 1) {
            return true;
        }
        if (player == 'X' && row == height - 1) {
            return true;
        }
        visited[row][col] = true;
        int[] rowDirections = {-1, -1, 0, 1, 1, 0};
        int[] colDirections = {0, 1, 1, 0, -1, -1};
        for (int i = 0; i < 6; i++) {
            int newRow = row + rowDirections[i];
            int newCol = col + colDirections[i];
            if (isValid(newRow, newCol) && !visited[newRow][newCol] && board[newRow].charAt(newCol) == player) {
                if (dfs(newRow, newCol, visited, player)) {
                    return true;
                }
            }
        }
        return false;
    }

    private boolean isValid(int row, int col) {
        return row >= 0 && row < height && col >= 0 && col < width;
    }
}

enum Winner {
    O,
    X,
    NONE
}