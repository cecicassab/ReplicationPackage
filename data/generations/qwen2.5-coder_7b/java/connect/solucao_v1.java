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
        Set<Integer> playerO = new HashSet<>();
        Set<Integer> playerX = new HashSet<>();

        // Initialize playerO with top row and playerX with left column
        for (int i = 0; i < width; i++) {
            playerO.add(i);
            playerX.add(i * width);
        }

        // Initialize playerO with bottom row and playerX with right column
        for (int i = 0; i < width; i++) {
            playerO.add((height - 1) * width + i);
            playerX.add((height - 1) * width + width - 1 - i);
        }

        // Check for connections
        for (int i = 0; i < height; i++) {
            for (int j = 0; j < width; j++) {
                if (board[i].charAt(j) == 'O') {
                    if (i > 0 && board[i - 1].charAt(j) == 'O') {
                        playerO.add(i * width + j);
                        playerO.add((i - 1) * width + j);
                    }
                    if (j > 0 && board[i].charAt(j - 1) == 'O') {
                        playerO.add(i * width + j);
                        playerO.add(i * width + j - 1);
                    }
                    if (i < height - 1 && board[i + 1].charAt(j) == 'O') {
                        playerO.add(i * width + j);
                        playerO.add((i + 1) * width + j);
                    }
                    if (j < width - 1 && board[i].charAt(j + 1) == 'O') {
                        playerO.add(i * width + j);
                        playerO.add(i * width + j + 1);
                    }
                } else if (board[i].charAt(j) == 'X') {
                    if (i > 0 && board[i - 1].charAt(j) == 'X') {
                        playerX.add(i * width + j);
                        playerX.add((i - 1) * width + j);
                    }
                    if (j > 0 && board[i].charAt(j - 1) == 'X') {
                        playerX.add(i * width + j);
                        playerX.add(i * width + j - 1);
                    }
                    if (i < height - 1 && board[i + 1].charAt(j) == 'X') {
                        playerX.add(i * width + j);
                        playerX.add((i + 1) * width + j);
                    }
                    if (j < width - 1 && board[i].charAt(j + 1) == 'X') {
                        playerX.add(i * width + j);
                        playerX.add(i * width + j + 1);
                    }
                }
            }
        }

        // Check if playerO has connected top and bottom
        for (int i = 0; i < width; i++) {
            if (playerO.contains(i) && playerO.contains((height - 1) * width + i)) {
                return Winner.O;
            }
        }

        // Check if playerX has connected left and right
        for (int i = 0; i < height; i++) {
            if (playerX.contains(i * width) && playerX.contains(i * width + width - 1)) {
                return Winner.X;
            }
        }

        return Winner.NONE;
    }
}

enum Winner {
    O, X, NONE
}