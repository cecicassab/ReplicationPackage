import java.awt.Point;
import java.util.*;

class GoCounting {

    private char[][] board;
    private int rows;
    private int cols;
    private Player[][] territoryOwner;

    GoCounting(String board) {
        this.board = parseBoard(board);
        this.rows = board.length;
        this.cols = board[0].length;
        this.territoryOwner = new Player[rows][cols];
    }

    Player getTerritoryOwner(int x, int y) {
        if (x < 0 || x >= rows || y < 0 || y >= cols) {
            throw new IllegalArgumentException("Invalid coordinates");
        }
        return territoryOwner[x][y];
    }

    Set<Point> getTerritory(int x, int y) {
        if (x < 0 || x >= rows || y < 0 || y >= cols) {
            throw new IllegalArgumentException("Invalid coordinates");
        }
        Player owner = territoryOwner[x][y];
        if (owner == null) {
            return Collections.emptySet();
        }
        Set<Point> territory = new HashSet<>();
        dfs(x, y, owner, territory);
        return territory;
    }

    Map<Player, Set<Point>> getTerritories() {
        Map<Player, Set<Point>> territories = new HashMap<>();
        for (int i = 0; i < rows; i++) {
            for (int j = 0; j < cols; j++) {
                if (territoryOwner[i][j] == null && board[i][j] == 'O') {
                    Player owner = determineOwner(i, j);
                    Set<Point> territory = new HashSet<>();
                    dfs(i, j, owner, territory);
                    territories.putIfAbsent(owner, new HashSet<>());
                    territories.get(owner).addAll(territory);
                }
            }
        }
        return territories;
    }

    private char[][] parseBoard(String board) {
        String[] lines = board.split("\n");
        char[][] boardArray = new char[lines.length][];
        for (int i = 0; i < lines.length; i++) {
            boardArray[i] = lines[i].toCharArray();
        }
        return boardArray;
    }

    private void dfs(int x, int y, Player owner, Set<Point> territory) {
        if (x < 0 || x >= rows || y < 0 || y >= cols || territoryOwner[x][y] != null || board[x][y] != 'O') {
            return;
        }
        territoryOwner[x][y] = owner;
        territory.add(new Point(x, y));
        dfs(x + 1, y, owner, territory);
        dfs(x - 1, y, owner, territory);
        dfs(x, y + 1, owner, territory);
        dfs(x, y - 1, owner, territory);
    }

    private Player determineOwner(int x, int y) {
        Set<Player> neighbors = new HashSet<>();
        if (x > 0) {
            neighbors.add(territoryOwner[x - 1][y]);
        }
        if (x < rows - 1) {
            neighbors.add(territoryOwner[x + 1][y]);
        }
        if (y > 0) {
            neighbors.add(territoryOwner[x][y - 1]);
        }
        if (y < cols - 1) {
            neighbors.add(territoryOwner[x][y + 1]);
        }
        if (neighbors.isEmpty()) {
            return Player.NONE;
        }
        if (neighbors.size() == 1) {
            return neighbors.iterator().next();
        }
        return Player.NONE;
    }

    enum Player {
        BLACK('B'),
        WHITE('W'),
        NONE('I');

        private final char symbol;

        Player(char symbol) {
            this.symbol = symbol;
        }

        public char getSymbol() {
            return symbol;
        }
    }
}