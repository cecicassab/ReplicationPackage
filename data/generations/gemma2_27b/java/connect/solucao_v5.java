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
                if (j + 1 < width && cells[j].equals(cells[j + 1])) {
                    if (i == 0 && cells[j].equals("O")) {
                        return Winner.O;
                    } else if (i == height - 1 && cells[j].equals("X")) {
                        return Winner.X;
                    }
                }
            }
        }

        // Check for diagonal connections (top-left to bottom-right)
        for (int i = 0; i < height - 1; i++) {
            for (int j = 0; j < width - 1; j++) {
                String cell = board[i].split(" ")[j];
                if (!cell.equals(".")) {
                    if (board[i + 1].split(" ")[j + 1].equals(cell)) {
                        if (i == 0 && cell.equals("O")) {
                            return Winner.O;
                        } else if (i == height - 2 && cell.equals("X")) {
                            return Winner.X;
                        }
                    }
                }
            }
        }

        // Check for diagonal connections (bottom-left to top-right)
        for (int i = height - 1; i > 0; i--) {
            for (int j = 0; j < width - 1; j++) {
                String cell = board[i].split(" ")[j];
                if (!cell.equals(".")) {
                    if (board[i - 1].split(" ")[j + 1].equals(cell)) {
                        if (i == height - 1 && cell.equals("O")) {
                            return Winner.O;
                        } else if (i == 1 && cell.equals("X")) {
                            return Winner.X;
                        }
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