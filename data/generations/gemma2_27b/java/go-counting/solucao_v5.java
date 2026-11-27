import java.awt.Point;
import java.util.HashMap;
import java.util.HashSet;
import java.util.Map;
import java.util.Set;

class GoCounting {

    private char[][] board;
    private int size;

    GoCounting(String board) {
        this.board = board.replaceAll("\\s+", "").toCharArray();
        this.size = (int) Math.sqrt(board.length());
    }

    Player getTerritoryOwner(int x, int y) {
        if (board[y * size + x] != ' ') {
            return board[y * size + x] == 'B' ? Player.BLACK : Player.WHITE;
        }
        Set<Point> territory = getTerritory(x, y);
        return territory.isEmpty() ? null : territory.stream().anyMatch(p -> board[p.y * size + p.x] == 'B') ? Player.BLACK : Player.WHITE;
    }

    Set<Point> getTerritory(int x, int y) {
        Set<Point> territory = new HashSet<>();
        if (board[y * size + x] != ' ') {
            return territory;
        }
        exploreTerritory(x, y, territory);
        return territory;
    }

    private void exploreTerritory(int x, int y, Set<Point> territory) {
        if (x < 0 || x >= size || y < 0 || y >= size || board[y * size + x] != ' ') {
            return;
        }
        territory.add(new Point(x, y));
        board[y * size + x] = '#'; // Mark as visited
        exploreTerritory(x + 1, y, territory);
        exploreTerritory(x - 1, y, territory);
        exploreTerritory(x, y + 1, territory);
        exploreTerritory(x, y - 1, territory);
    }

    Map<Player, Set<Point>> getTerritories() {
        Map<Player, Set<Point>> territories = new HashMap<>();
        territories.put(Player.BLACK, new HashSet<>());
        territories.put(Player.WHITE, new HashSet<>());
        for (int y = 0; y < size; y++) {
            for (int x = 0; x < size; x++) {
                if (board[y * size + x] == ' ') {
                    Set<Point> territory = getTerritory(x, y);
                    Player owner = getTerritoryOwner(x, y);
                    if (owner != null) {
                        territories.get(owner).addAll(territory);
                    }
                }
            }
        }
        return territories;
    }

}

enum Player {
    BLACK, WHITE
}