class StateOfTicTacToe {
    public GameState determineState(String[] board) {
        // Parse the board into a 3x3 grid
        char[][] grid = new char[3][3];
        for (int i = 0; i < 3; i++) {
            String row = board[i];
            String[] cells = row.split("\\|");
            if (cells.length != 3) {
                throw new IllegalArgumentException("Invalid board format.");
            }
            for (int j = 0; j < 3; j++) {
                String cell = cells[j].trim();
                if (cell.length() != 1) {
                    throw new IllegalArgumentException("Invalid cell content.");
                }
                char c = cell.charAt(0);
                if (c != 'X' && c != 'O' && c != ' ') {
                    throw new IllegalArgumentException("Invalid cell content.");
                }
                grid[i][j] = c;
            }
        }

        // Count X and O
        int xCount = 0, oCount = 0;
        for (int i = 0; i < 3; i++) {
            for (int j = 0; j < 3; j++) {
                if (grid[i][j] == 'X') {
                    xCount++;
                } else if (grid[i][j] == 'O') {
                    oCount++;
                }
            }
        }

        // Check if counts are valid
        if (xCount != oCount && xCount != oCount + 1) {
            throw new IllegalArgumentException("Invalid move counts.");
        }

        // Check if both players have winning conditions
        boolean xWins = hasWon(grid, 'X');
        boolean oWins = hasWon(grid, 'O');
        if (xWins && oWins) {
            throw new IllegalArgumentException("Both players can't win.");
        }

        // Check if someone has won and counts are correct
        if (xWins) {
            if (xCount != oCount + 1) {
                throw new IllegalArgumentException("Invalid state after X win.");
            }
        }
        if (oWins) {
            if (oCount != xCount) {
                throw new IllegalArgumentException("Invalid state after O win.");
            }
        }

        // Determine the game state
        if (xWins || oWins) {
            return GameState.WIN;
        } else if (xCount + oCount == 9) {
            return GameState.DRAW;
        } else {
            return GameState.ONGOING;
        }
    }

    private boolean hasWon(char[][] grid, char player) {
        // Check rows
        for (int i = 0; i < 3; i++) {
            if (grid[i][0] == player && grid[i][1] == player && grid[i][2] == player) {
                return true;
            }
        }
        // Check columns
        for (int j = 0; j < 3; j++) {
            if (grid[0][j] == player && grid[1][j] == player && grid[2][j] == player) {
                return true;
            }
        }
        // Check diagonals
        if (grid[0][0] == player && grid[1][1] == player && grid[2][2] == player) {
            return true;
        }
        if (grid[0][2] == player && grid[1][1] == player && grid[2][0] == player) {
            return true;
        }
        return false;
    }
}