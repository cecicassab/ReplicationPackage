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
        if (hasWon('O')) {
            return Winner.O;
        } else if (hasWon('X')) {
            return Winner.X;
        } else {
            return Winner.NONE;
        }
    }

    private boolean hasWon(char player) {
        boolean[][] visited = new boolean[height][width];
        if (player == 'O') {
            for (int row = 0; row < height; row++) {
                if (board[row].charAt(0) == player && dfs(row, 0, player, visited)) {
                    return true;
                }
            }
        } else if (player == 'X') {
            for (int col = 0; col < width; col++) {
                if (board[0].charAt(col) == player && dfs(0, col, player, visited)) {
                    return true;
                }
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

        int[] dr = {-1, 1, 0, 0, -1, 1};
        int[] dc = {0, 0, -1, 1, -1, 1};

        for (int i = 0; i < 6; i++) {
            if (dfs(row + dr[i], col + dc[i], player, visited)) {
                return true;
            }
        }

        return false;
    }

    public enum Winner {
        O, X, NONE
    }
}