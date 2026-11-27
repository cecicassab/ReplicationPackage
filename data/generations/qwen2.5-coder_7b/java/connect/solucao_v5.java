import java.util.HashSet;
import java.util.Set;

class Connect {
    private String[] board;
    private int rows;
    private int cols;

    public Connect(String[] board) {
        this.board = board;
        this.rows = board.length;
        this.cols = board[0].length();
    }

    public Winner computeWinner() {
        Set<Integer> playerOWin = new HashSet<>();
        Set<Integer> playerXWin = new HashSet<>();

        // Check horizontal connections for player X
        for (int i = 0; i < rows; i++) {
            for (int j = 0; j < cols - 1; j++) {
                if (board[i].charAt(j) == 'X' && board[i].charAt(j + 1) == 'X') {
                    playerXWin.add(i * cols + j);
                    playerXWin.add(i * cols + j + 1);
                }
            }
        }

        // Check vertical connections for player O
        for (int j = 0; j < cols; j++) {
            for (int i = 0; i < rows - 1; i++) {
                if (board[i].charAt(j) == 'O' && board[i + 1].charAt(j) == 'O') {
                    playerOWin.add(i * cols + j);
                    playerOWin.add((i + 1) * cols + j);
                }
            }
        }

        // Check diagonal connections for player O
        for (int i = 0; i < rows - 1; i++) {
            for (int j = 0; j < cols - 1; j++) {
                if (board[i].charAt(j) == 'O' && board[i + 1].charAt(j + 1) == 'O') {
                    playerOWin.add(i * cols + j);
                    playerOWin.add((i + 1) * cols + j + 1);
                }
            }
        }

        // Check anti-diagonal connections for player O
        for (int i = 0; i < rows - 1; i++) {
            for (int j = 1; j < cols; j++) {
                if (board[i].charAt(j) == 'O' && board[i + 1].charAt(j - 1) == 'O') {
                    playerOWin.add(i * cols + j);
                    playerOWin.add((i + 1) * cols + j - 1);
                }
            }
        }

        // Check if player X has a winning connection
        for (int i = 0; i < rows; i++) {
            if (playerXWin.contains(i * cols) && playerXWin.contains(i * cols + cols - 1)) {
                return Winner.X;
            }
        }

        // Check if player O has a winning connection
        for (int j = 0; j < cols; j++) {
            if (playerOWin.contains(j) && playerOWin.contains((rows - 1) * cols + j)) {
                return Winner.O;
            }
        }

        return Winner.NONE;
    }

    public enum Winner {
        X, O, NONE
    }
}