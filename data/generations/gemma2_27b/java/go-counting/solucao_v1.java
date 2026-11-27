import java.awt.Point;
import java.util.HashMap;
import java.util.HashSet;
import java.util.Map;
import java.util.Set;

class GoCounting {

    private char[][] board;
    private int size;

    GoCounting(String board) {
        this.board = parseBoard(board);
        this.size = board.length() / (2 * size);
    }

    private char[][] parseBoard(String board) {
        String[] rows = board.split("\n");
        char[][] parsedBoard = new char[rows.length][rows[0].length()];
        for (int i = 0; i < rows.length; i++) {
            for (int j = 0; j < rows[i].length(); j++) {
                parsedBoard[i][j] = rows[i].charAt(j);
            }
        }
        return parsedBoard;
    }

    Player getTerritoryOwner(int x, int y) {
        if (board[y][x] != '.') {
            return board[y][x] == 'B' ? Player.BLACK : Player.WHITE;
        }
        Set<Point> territory = getTerritory(x, y);
        return territory.isEmpty() ? null : territory.iterator().next().x == x && territory.iterator().next().y == y ?
                (territory.size() % 2 == 0 ? Player.WHITE : Player.BLACK) : null;
    }

    Set<Point> getTerritory(int x, int y) {
        if (board[y][x] != '.') {
            return new HashSet<>();
        }
        Set<Point> visited = new HashSet<>();
        Set<Point> territory = new HashSet<>();
        exploreTerritory(x, y, visited, territory);
        return territory;
    }

    private void exploreTerritory(int x, int y, Set<Point> visited, Set<Point> territory) {
        if (x < 0 || x >= size || y < 0 || y >= size || visited.contains(new Point(x, y)) || board[y][x] != '.') {
            return;
        }
        visited.add(new Point(x, y));
        territory.add(new Point(x, y));
        exploreTerritory(x + 1, y, visited, territory);
        exploreTerritory(x - 1, y, visited, territory);
        exploreTerritory(x, y + 1, visited, territory);
        exploreTerritory(x, y - 1, visited, territory);
    }

    Map<Player, Set<Point>> getTerritories() {
        Map<Player, Set<Point>> territories = new HashMap<>();
        territories.put(Player.BLACK, new HashSet<>());
        territories.put(Player.WHITE, new HashSet<>());
        for (int y = 0; y < size; y++) {
            for (int x = 0; x < size; x++) {
                Player owner = getTerritoryOwner(x, y);
                if (owner != null) {
                    territories.get(owner).addAll(getTerritory(x, y));
                }
            }
        }
        return territories;
    }

}

enum Player {
    BLACK, WHITE
}