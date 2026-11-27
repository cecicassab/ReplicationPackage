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
        this.territories.put(Player.ONE, new HashSet<>());
        this.territories.put(Player.TWO, new HashSet<>());
    }

    Player getTerritoryOwner(int x, int y) {
        if (x < 0 || x >= board.length() || y < 0 || y >= board.length()) {
            return null;
        }
        char owner = board.charAt(x + y * board.length());
        if (owner == '1') {
            return Player.ONE;
        } else if (owner == '2') {
            return Player.TWO;
        } else {
            return null;
        }
    }

    Set<Point> getTerritory(int x, int y) {
        Player owner = getTerritoryOwner(x, y);
        if (owner == null) {
            return null;
        }
        Set<Point> territory = territories.get(owner);
        if (territory.contains(new Point(x, y))) {
            return territory;
        }
        Set<Point> newTerritory = new HashSet<>();
        Set<Point> visited = new HashSet<>();
        Set<Point> toVisit = new HashSet<>();
        toVisit.add(new Point(x, y));
        while (!toVisit.isEmpty()) {
            Point current = toVisit.iterator().next();
            toVisit.remove(current);
            if (visited.contains(current)) {
                continue;
            }
            visited.add(current);
            if (current.x > 0) {
                Point left = new Point(current.x - 1, current.y);
                Player leftOwner = getTerritoryOwner(left.x, left.y);
                if (leftOwner == owner || (leftOwner == null && territory.contains(left))) {
                    newTerritory.add(left);
                    toVisit.add(left);
                }
            }
            if (current.x < board.length() - 1) {
                Point right = new Point(current.x + 1, current.y);
                Player rightOwner = getTerritoryOwner(right.x, right.y);
                if (rightOwner == owner || (rightOwner == null && territory.contains(right))) {
                    newTerritory.add(right);
                    toVisit.add(right);
                }
            }
            if (current.y > 0) {
                Point up = new Point(current.x, current.y - 1);
                Player upOwner = getTerritoryOwner(up.x, up.y);
                if (upOwner == owner || (upOwner == null && territory.contains(up))) {
                    newTerritory.add(up);
                    toVisit.add(up);
                }
            }
            if (current.y < board.length() - 1) {
                Point down = new Point(current.x, current.y + 1);
                Player downOwner = getTerritoryOwner(down.x, down.y);
                if (downOwner == owner || (downOwner == null && territory.contains(down))) {
                    newTerritory.add(down);
                    toVisit.add(down);
                }
            }
        }
        territory.addAll(newTerritory);
        return territory;
    }

    Map<Player, Set<Point>> getTerritories() {
        for (int x = 0; x < board.length(); x++) {
            for (int y = 0; y < board.length(); y++) {
                getTerritory(x, y);
            }
        }
        return territories;
    }

}

enum Player {
    ONE, TWO
}