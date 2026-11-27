import java.util.HashSet;
import java.util.Set;

enum GameState {
    ONGOING,
    DRAW,
    WIN
}

class StateOfTicTacToe {
    public GameState determineState(String[] board) {
        if (board.length != 3 || board[0].length() != 3) {
            throw new IllegalArgumentException("Invalid board size");
        }

        Set<String> winCombinations = new HashSet<>();
        winCombinations.add("XXX");
        winCombinations.add("OOO");

        int xCount = 0;
        int oCount = 0;
        boolean xTurn = true;

        for (int i = 0; i < 3; i++) {
            for (int j = 0; j < 3; j++) {
                char cell = board[i].charAt(j);
                if (cell == 'X') {
                    xCount++;
                } else if (cell == 'O') {
                    oCount++;
                } else if (cell != ' ') {
                    throw new IllegalArgumentException("Invalid character in board");
                }

                if (xTurn && cell == 'O' || !xTurn && cell == 'X') {
                    throw new IllegalArgumentException("Invalid turn order");
                }

                if (i == 0 && j == 0) {
                    winCombinations.add("" + cell + cell + cell);
                } else if (i == 0 && j == 1) {
                    winCombinations.add("" + cell + cell + cell);
                } else if (i == 0 && j == 2) {
                    winCombinations.add("" + cell + cell + cell);
                } else if (i == 1 && j == 0) {
                    winCombinations.add("" + cell + cell + cell);
                } else if (i == 1 && j == 1) {
                    winCombinations.add("" + cell + cell + cell);
                } else if (i == 1 && j == 2) {
                    winCombinations.add("" + cell + cell + cell);
                } else if (i == 2 && j == 0) {
                    winCombinations.add("" + cell + cell + cell);
                } else if (i == 2 && j == 1) {
                    winCombinations.add("" + cell + cell + cell);
                } else if (i == 2 && j == 2) {
                    winCombinations.add("" + cell + cell + cell);
                }
            }
        }

        if (xCount < oCount || xCount - oCount > 1) {
            throw new IllegalArgumentException("Invalid turn order");
        }

        for (String combination : winCombinations) {
            if (board[0].contains(combination) || board[1].contains(combination) || board[2].contains(combination)) {
                return GameState.WIN;
            }
        }

        if (xCount + oCount == 9) {
            return GameState.DRAW;
        }

        return GameState.ONGOING;
    }
}