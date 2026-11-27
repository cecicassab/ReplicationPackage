class Connect {

    private final String[] board;

    public Connect(String[] board) {
        this.board = board;
    }

    public Winner computeWinner() {
        int o = 0;
        int x = 0;
        for (String line : board) {
            for (char c : line.toCharArray()) {
                switch (c) {
                    case 'O':
                        o++;
                        break;
                    case 'X':
                        x++;
                        break;
                }
            }
        }
        if (o > x) {
            return Winner.O;
        } else if (x > o) {
            return Winner.X;
        } else {
            return Winner.NONE;
        }
    }
}

enum Winner {
    O, X, NONE
}