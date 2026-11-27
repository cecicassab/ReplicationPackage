import java.awt.Point;
import java.util.*;

class GoCounting {

    private final char[][] board;
    private final int width;
    private final int height;

    GoCounting(String board) {
        String[] lines = board.split("\n");
        this.height = lines.length;
        this.width = lines[0].length();
        this.board = new char[height][width];
        for (int y = 0; y < height; y++) {
            this.board[y] = lines[y].toCharArray();
        }
    }

    Player getTerritoryOwner(int x, int y) {
        Set<Point> territory = getTerritory(x, y);
        if (territory.isEmpty()) {
            return null;
        }
        Player owner = null;
        for (Point p : territory) {
            Player neighborOwner = getOwnerOfNeighbor(p.x, p.y);
            if (neighborOwner != null) {
                if (owner == null) {
                    owner = neighborOwner;
                } else if (owner != neighborOwner) {
                    return null; // Contested territory
                }
            }
        }
        return owner;
    }

    Set<Point> getTerritory(int x, int y) {
        Set<Point> territory = new HashSet<>();
        Set<Point> visited = new HashSet<>();
        Queue<Point> queue = new LinkedList<>();
        queue.add(new Point(x, y));
        visited.add(new Point(x, y));

        while (!queue.isEmpty()) {
            Point current = queue.poll();
            if (isValidPoint(current.x, current.y) && board[current.y][current.x] == ' ') {
                territory.add(current);
                for (Point neighbor : getNeighbors(current.x, current.y)) {
                    if (isValidPoint(neighbor.x, neighbor.y) && !visited.contains(neighbor)) {
                        visited.add(neighbor);
                        queue.add(neighbor);
                    }
                }
            }
        }
        return territory;
    }

    Map<Player, Set<Point>> getTerritories() {
        Map<Player, Set<Point>> territories = new HashMap<>();
        boolean[][] visited = new boolean[height][width];
        for (int y = 0; y < height; y++) {
            for (int x = 0; x < width; x++) {
                if (board[y][x] == ' ' && !visited[y][x]) {
                    Set<Point> territory = getTerritory(x, y);
                    Player owner = getTerritoryOwner(x, y);
                    if (owner != null) {
                        territories.computeIfAbsent(owner, k -> new HashSet<>()).addAll(territory);
                    }
                    for (Point p : territory) {
                        visited[p.y][p.x] = true;
                    }
                }
            }
        }
        return territories;
    }

    private boolean isValidPoint(int x, int y) {
        return x >= 0 && x < width && y >= 0 && y < height;
    }

    private List<Point> getNeighbors(int x, int y) {
        List<Point> neighbors = new ArrayList<>();
        neighbors.add(new Point(x + 1, y));
        neighbors.add(new Point(x - 1, y));
        neighbors.add(new Point(x, y + 1));
        neighbors.add(new Point(x, y - 1));
        return neighbors;
    }

    private Player getOwnerOfNeighbor(int x, int y) {
        for (Point neighbor : getNeighbors(x, y)) {
            if (isValidPoint(neighbor.x, neighbor.y)) {
                char stone = board[neighbor.y][neighbor.x];
                if (stone == 'O') {
                    return Player.WHITE;
                } else if (stone == 'X') {
                    return Player.BLACK;
                }
            }
        }
        return null;
    }

    enum Player {
        BLACK, WHITE
    }
}