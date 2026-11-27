import java.awt.Point;
import java.util.HashMap;
import java.util.HashSet;
import java.util.Map;
import java.util.Set;

class GoCounting {

    private enum Player {
        black, white, none
    }

    private final String board;
    private final Map<Player, Set<Point>> territories;

    GoCounting(String board) {
        this.board = board;
        this.territories = new HashMap<>();
        this.territories.put(Player.black, new HashSet<>());
        this.territories.put(Player.white, new HashSet<>());
    }

    Player getTerritoryOwner(int x, int y) {
        if (x < 0 || x >= board.length() || y < 0 || y >= board.length()) {
            return Player.none;
        }
        char c = board.charAt(x + y * board.length());
        if (c == 'B') {
            return Player.black;
        } else if (c == 'W') {
            return Player.white;
        } else {
            return Player.none;
        }
    }

    Set<Point> getTerritory(int x, int y) {
        Player owner = getTerritoryOwner(x, y);
        if (owner != Player.none) {
            return territories.get(owner);
        }
        Set<Point> points = new HashSet<>();
        Player me = getTerritoryOwner(x, y);
        if (me == Player.none) {
            return points;
        }
        Set<Point> checked = new HashSet<>();
        Set<Point> toCheck = new HashSet<>();
        toCheck.add(new Point(x, y));
        while (!toCheck.isEmpty()) {
            Point p = toCheck.iterator().next();
            toCheck.remove(p);
            if (checked.contains(p)) {
                continue;
            }
            checked.add(p);
            if (me == getTerritoryOwner(p.x, p.y)) {
                points.add(p);
                if (p.x > 0) {
                    toCheck.add(new Point(p.x - 1, p.y));
                }
                if (p.x < board.length() - 1) {
                    toCheck.add(new Point(p.x + 1, p.y));
                }
                if (p.y > 0) {
                    toCheck.add(new Point(p.x, p.y - 1));
                }
                if (p.y < board.length() - 1) {
                    toCheck.add(new Point(p.x, p.y + 1));
                }
            }
        }
        territories.get(me).addAll(points);
        return points;
    }

    Map<Player, Set<Point>> getTerritories() {
        return territories;
    }

}