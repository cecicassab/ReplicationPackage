import java.util.Arrays;

class StateOfTicTacToe {
    public GameState determineState(String[] board) {
        if (Arrays.stream(board).anyMatch(row -> row.chars().distinct().count() > 1)) {
            throw new IllegalArgumentException("Invalid board: wrong turn order");
        }

        if (Arrays.stream(board).anyMatch(row -> row.contains("X") && row.contains("O"))) {
            throw new IllegalArgumentException("Invalid board: continued playing after win");
        }

        if (Arrays.stream(board).anyMatch(row -> row.chars().distinct().count() == 1)) {
            return GameState.ongoing;
        }

        if (Arrays.stream(board).allMatch(row -> row.equals("XXX"))) {
            return GameState.winX;
        }

        if (Arrays.stream(board).allMatch(row -> row.equals("OOO"))) {
            return GameState.winO;
        }

        if (Arrays.asList(board[0].charAt(0), board[1].charAt(1), board[2].charAt(2)).toString().equals("XXX")) {
            return GameState.winX;
        }

        if (Arrays.asList(board[0].charAt(0), board[1].charAt(1), board[2].charAt(2)).toString().equals("OOO")) {
            return GameState.winO;
        }

        if (Arrays.asList(board[0].charAt(2), board[1].charAt(1), board[2].charAt(0)).toString().equals("XXX")) {
            return GameState.winX;
        }

        if (Arrays.asList(board[0].charAt(2), board[1].charAt(1), board[2].charAt(0)).toString().equals("OOO")) {
            return GameState.winO;
        }

        if (Arrays.stream(board).allMatch(row -> row.equals(""))) {
            return GameState.draw;
        }

        return GameState.ongoing;
    }
}

enum GameState {
    ongoing,
    draw,
    winX,
    winO
}