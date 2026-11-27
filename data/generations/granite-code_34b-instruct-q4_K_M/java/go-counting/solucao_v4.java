import java.awt.Point;
import java.util.HashMap;
import java.util.HashSet;
import java.util.Map;
import java.util.Set;

class GoCounting {
    private final char[][] board;
    private final Map<Player, Set<Point>> territories;

    GoCounting(String board) {
        this.board = board.chars().mapToObj(c -> String.valueOf((char) c)).toArray(String[]::new);
        this.territories = new HashMap<>();
    }

    Player getTerritoryOwner(int x, int y) {
        if (x < 0 || x >= board.length || y < 0 || y >= board[x].length()) {
            return Player.NONE;
        }
        char stone = board[x].charAt(y);
        if (stone == Player.BLACK.getStone()) {
            return Player.BLACK;
        } else if (stone == Player.WHITE.getStone()) {
            return Player.WHITE;
        } else {
            return Player.NONE;
        }
    }

    Set<Point> getTerritory(int x, int y) {
        Player owner = getTerritoryOwner(x, y);
        if (owner == Player.NONE) {
            return new HashSet<>();
        }
        if (territories.containsKey(owner)) {
            return territories.get(owner);
        }
        Set<Point> territory = new HashSet<>();
        Set<Point> visited = new HashSet<>();
        Set<Point> toVisit = new HashSet<>();
        toVisit.add(new Point(x, y));
        while (!toVisit.isEmpty()) {
            Point current = toVisit.iterator().next();
            toVisit.remove(current);
            visited.add(current);
            territory.add(current);
            int currentX = current.x;
            int currentY = current.y;
            if (currentX > 0) {
                Point left = new Point(currentX - 1, currentY);
                if (visited.contains(left)) {
                    continue;
                }
                Player leftOwner = getTerritoryOwner(left.x, left.y);
                if (leftOwner == owner) {
                    toVisit.add(left);
                }
            }
            if (currentX < board.length - 1) {
                Point right = new Point(currentX + 1, currentY);
                if (visited.contains(right)) {
                    continue;
                }
                Player rightOwner = getTerritoryOwner(right.x, right.y);
                if (rightOwner == owner) {
                    toVisit.add(right);
                }
            }
            if (currentY > 0) {
                Point up = new Point(currentX, currentY - 1);
                if (visited.contains(up)) {
                    continue;
                }
                Player upOwner = getTerritoryOwner(up.x, up.y);
                if (upOwner == owner) {
                    toVisit.add(up);
                }
            }
            if (currentY < board[currentX].length() - 1) {
                Point down = new Point(currentX, currentY + 1);
                if (visited.contains(down)) {
                    continue;
                }
                Player downOwner = getTerritoryOwner(down.x, down.y);
                if (downOwner == owner) {
                    toVisit.add(down);
                }
            }
        }
        territories.put(owner, territory);
        return territory;
    }

    Map<Player, Set<Point>> getTerritories() {
        if (!territories.isEmpty()) {
            return territories;
        }
        for (int x = 0; x < board.length; x++) {
            for (int y = 0; y < board[x].length(); y++) {
                getTerritory(x, y);
            }
        }
        return territories;
    }
}

enum Player {
    BLACK('B'),
    WHITE('W'),
    NONE('I');

    private final char stone;

    Player(char stone) {
        this.stone = stone;
    }

    char getStone() {
        return stone;
    }
}