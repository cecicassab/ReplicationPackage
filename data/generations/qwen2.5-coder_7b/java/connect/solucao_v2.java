import java.util.HashSet;
import java.util.Set;

class Connect {

    private final String[] board;
    private final int width;
    private final int height;

    public Connect(String[] board) {
        this.board = board;
        this.height = board.length;
        this.width = board[0].length();
    }

    public Winner computeWinner() {
        Set<Integer> playerOWin = new HashSet<>();
        Set<Integer> playerXWin = new HashSet<>();

        // Check for player O win (top to bottom)
        for (int col = 0; col < width; col++) {
            if (board[0].charAt(col) == 'O') {
                playerOWin.add(col);
            }
            if (board[height - 1].charAt(col) == 'O') {
                playerOWin.add(col);
            }
        }

        // Check for player X win (left to right)
        for (int row = 0; row < height; row++) {
            if (board[row].charAt(0) == 'X') {
                playerXWin.add(row);
            }
            if (board[row].charAt(width - 1) == 'X') {
                playerXWin.add(row);
            }
        }

        // Check for connections
        for (int col = 0; col < width; col++) {
            if (board[0].charAt(col) == 'O' && isConnected(playerOWin, col, 0, 1, 0)) {
                return Winner.O;
            }
            if (board[height - 1].charAt(col) == 'O' && isConnected(playerOWin, col, height - 1, -1, 0)) {
                return Winner.O;
            }
        }

        for (int row = 0; row < height; row++) {
            if (board[row].charAt(0) == 'X' && isConnected(playerXWin, row, 0, 0, 1)) {
                return Winner.X;
            }
            if (board[row].charAt(width - 1) == 'X' && isConnected(playerXWin, row, width - 1, 0, -1)) {
                return Winner.X;
            }
        }

        return Winner.NONE;
    }

    private boolean isConnected(Set<Integer> visited, int row, int col, int dRow, int dCol) {
        if (row < 0 || row >= height || col < 0 || col >= width || board[row].charAt(col) != 'O') {
            return false;
        }
        if (visited.contains(row * width + col)) {
            return false;
        }
        visited.add(row * width + col);
        if (dRow == 0 && dCol == 0) {
            return true;
        }
        return isConnected(visited, row + dRow, col + dCol, dRow, dCol);
    }

    public enum Winner {
        O,
        X,
        NONE
    }
}