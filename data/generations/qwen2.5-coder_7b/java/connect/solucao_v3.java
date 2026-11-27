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
        Set<Integer> playerOWins = new HashSet<>();
        Set<Integer> playerXWins = new HashSet<>();

        // Check horizontal connections for player O
        for (int i = 0; i < height; i++) {
            for (int j = 0; j < width - 1; j++) {
                if (board[i].charAt(j) == 'O' && board[i].charAt(j + 1) == 'O') {
                    playerOWins.add(i * width + j);
                    playerOWins.add(i * width + j + 1);
                }
            }
        }

        // Check vertical connections for player O
        for (int i = 0; i < height - 1; i++) {
            for (int j = 0; j < width; j++) {
                if (board[i].charAt(j) == 'O' && board[i + 1].charAt(j) == 'O') {
                    playerOWins.add(i * width + j);
                    playerOWins.add((i + 1) * width + j);
                }
            }
        }

        // Check horizontal connections for player X
        for (int i = 0; i < height; i++) {
            for (int j = 0; j < width - 1; j++) {
                if (board[i].charAt(j) == 'X' && board[i].charAt(j + 1) == 'X') {
                    playerXWins.add(i * width + j);
                    playerXWins.add(i * width + j + 1);
                }
            }
        }

        // Check vertical connections for player X
        for (int i = 0; i < height - 1; i++) {
            for (int j = 0; j < width; j++) {
                if (board[i].charAt(j) == 'X' && board[i + 1].charAt(j) == 'X') {
                    playerXWins.add(i * width + j);
                    playerXWins.add((i + 1) * width + j);
                }
            }
        }

        // Check if player O has a winning connection
        for (int i = 0; i < width; i++) {
            if (playerOWins.contains(i)) {
                for (int j = height - 1; j >= 0; j--) {
                    if (playerOWins.contains(j * width + i)) {
                        return Winner.O;
                    }
                }
            }
        }

        // Check if player X has a winning connection
        for (int i = 0; i < height; i++) {
            if (playerXWins.contains(i * width)) {
                for (int j = 0; j < width; j++) {
                    if (playerXWins.contains(i * width + j)) {
                        return Winner.X;
                    }
                }
            }
        }

        return Winner.NONE;
    }
}

enum Winner {
    O, X, NONE
}