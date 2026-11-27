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
        return getTerritory(x, y).stream().findFirst().map(territories::get).map(Set::size).map(size -> size > 0 ? size : -size).map(Math::abs).map(size -> size % 2 == 0 ? Player.ONE : Player.TWO).orElse(null);
    }

    Set<Point> getTerritory(int x, int y) {
        Player owner = getTerritoryOwner(x, y);
        if (owner == null) {
            return new HashSet<>();
        }
        Set<Point> territory = territories.get(owner);
        if (territory.contains(new Point(x, y))) {
            return territory;
        }
        Set<Point> newTerritory = new HashSet<>();
        Set<Point> toVisit = new HashSet<>();
        toVisit.add(new Point(x, y));
        while (!toVisit.isEmpty()) {
            Point current = toVisit.iterator().next();
            toVisit.remove(current);
            if (!territory.contains(current)) {
                territory.add(current);
                newTerritory.add(current);
            }
            if (current.x > 0) {
                toVisit.add(new Point(current.x - 1, current.y));
            }
            if (current.x < 8) {
                toVisit.add(new Point(current.x + 1, current.y));
            }
            if (current.y > 0) {
                toVisit.add(new Point(current.x, current.y - 1));
            }
            if (current.y < 8) {
                toVisit.add(new Point(current.x, current.y + 1));
            }
        }
        return newTerritory;
    }

    Map<Player, Set<Point>> getTerritories() {
        for (int x = 0; x < 9; x++) {
            for (int y = 0; y < 9; y++) {
                getTerritory(x, y);
            }
        }
        return territories;
    }

}

enum Player {
    ONE, TWO
}