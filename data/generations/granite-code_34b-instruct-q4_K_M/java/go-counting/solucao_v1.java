import java.awt.Point;
import java.util.HashMap;
import java.util.HashSet;
import java.util.Map;
import java.util.Set;

class GoCounting {

    private final String board;
    private final Map<Player, Set<Point>> territories;

    GoCounting(String board) {
        this.board = board;
        this.territories = new HashMap<>();
        territories.put(Player.ONE, new HashSet<>());
        territories.put(Player.TWO, new HashSet<>());
    }

    Player getTerritoryOwner(int x, int y) {
        if (territories.get(Player.ONE).contains(new Point(x, y))) {
            return Player.ONE;
        } else if (territories.get(Player.TWO).contains(new Point(x, y))) {
            return Player.TWO;
        } else {
            return null;
        }
    }

    Set<Point> getTerritory(int x, int y) {
        Set<Point> territory = new HashSet<>();
        getTerritory(x, y, territory);
        return territory;
    }

    private void getTerritory(int x, int y, Set<Point> territory) {
        if (x < 0 || x >= board.length() || y < 0 || y >= board.length()) {
            return;
        }
        if (territory.contains(new Point(x, y))) {
            return;
        }
        if (board.charAt(x) == 'O' && board.charAt(y) == 'O') {
            territory.add(new Point(x, y));
            getTerritory(x + 1, y, territory);
            getTerritory(x - 1, y, territory);
            getTerritory(x, y + 1, territory);
            getTerritory(x, y - 1, territory);
        }
    }

    Map<Player, Set<Point>> getTerritories() {
        for (int i = 0; i < board.length(); i++) {
            for (int j = 0; j < board.length(); j++) {
                getTerritory(i, j, territories.get(Player.ONE));
                getTerritory(i, j, territories.get(Player.TWO));
            }
        }
        return territories;
    }

    enum Player {
        ONE, TWO
    }

}