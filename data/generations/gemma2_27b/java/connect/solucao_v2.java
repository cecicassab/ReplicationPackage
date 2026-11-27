class Connect {

    private String[] board;
    private int width;
    private int height;

    public Connect(String[] board) {
        this.board = board;
        this.height = board.length;
        this.width = board[0].split(" ").length;
    }

    public Winner computeWinner() {
        // Check for horizontal connections
        for (int i = 0; i < height; i++) {
            String row = board[i];
            String[] cells = row.split(" ");
            for (int j = 0; j < width; j++) {
                if (cells[j].equals(".")) {
                    continue;
                }
                String player = cells[j];
                int count = 1;
                int k = j + 1;
                while (k < width && cells[k].equals(player)) {
                    count++;
                    k++;
                }
                if (count >= width) {
                    return player.equals("O") ? Winner.PLAYER_O : Winner.PLAYER_X;
                }
            }
        }

        // Check for vertical connections
        for (int j = 0; j < width; j++) {
            String player = null;
            int count = 0;
            for (int i = 0; i < height; i++) {
                String cell = board[i].split(" ")[j];
                if (!cell.equals(".")) {
                    if (player == null) {
                        player = cell;
                    }
                    if (cell.equals(player)) {
                        count++;
                    } else {
                        player = null;
                        count = 0;
                    }
                }
                if (count >= height) {
                    return player.equals("O") ? Winner.PLAYER_O : Winner.PLAYER_X;
                }
            }
        }

        return Winner.NONE;
    }
}

enum Winner {
    PLAYER_O, PLAYER_X, NONE
}