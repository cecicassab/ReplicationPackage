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
            Player neighborOwner = getNeighborOwner(p.x, p.y);
            if (neighborOwner != null) {
                if (owner == null) {
                    owner = neighborOwner;
                } else if (owner != neighborOwner) {
                    return null; // No single owner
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
            territory.add(current);

            for (Point neighbor : getNeighbors(current.x, current.y)) {
                if (visited.add(neighbor)) {
                    queue.add(neighbor);
                }
            }
        }

        return territory;
    }

    Map<Player, Set<Point>> getTerritories() {
        Map<Player, Set<Point>> territories = new EnumMap<>(Player.class);
        territories.put(Player.BLACK, new HashSet<>());
        territories.put(Player.WHITE, new HashSet<>());
        boolean[][] visited = new boolean[height][width];

        for (int y = 0; y < height; y++) {
            for (int x = 0; x < width; x++) {
                if (board[y][x] == ' ' && !visited[y][x]) {
                    Set<Point> territory = getTerritory(x, y);
                    Player owner = getTerritoryOwner(x, y);
                    if (owner != null) {
                        territories.get(owner).addAll(territory);
                    }
                    for (Point p : territory) {
                        visited[p.y][p.x] = true;
                    }
                }
            }
        }

        return territories;
    }

    private Set<Point> getNeighbors(int x, int y) {
        Set<Point> neighbors = new HashSet<>();
        if (x > 0 && board[y][x - 1] == ' ') {
            neighbors.add(new Point(x - 1, y));
        }
        if (x < width - 1 && board[y][x + 1] == ' ') {
            neighbors.add(new Point(x + 1, y));
        }
        if (y > 0 && board[y - 1][x] == ' ') {
            neighbors.add(new Point(x, y - 1));
        }
        if (y < height - 1 && board[y + 1][x] == ' ') {
            neighbors.add(new Point(x, y + 1));
        }
        return neighbors;
    }

    private Player getNeighborOwner(int x, int y) {
        if (x > 0 && board[y][x - 1] == 'O') {
            return Player.BLACK;
        }
        if (x < width - 1 && board[y][x + 1] == 'O') {
            return Player.BLACK;
        }
        if (y > 0 && board[y - 1][x] == 'O') {
            return Player.BLACK;
        }
        if (y < height - 1 && board[y + 1][x] == 'O') {
            return Player.BLACK;
        }
        if (x > 0 && board[y][x - 1] == 'X') {
            return Player.WHITE;
        }
        if (x < width - 1 && board[y][x + 1] == 'X') {
            return Player.WHITE;
        }
        if (y > 0 && board[y - 1][x] == 'X') {
            return Player.WHITE;
        }
        if (y < height - 1 && board[y + 1][x] == 'X') {
            return Player.WHITE;
        }
        return null;
    }

    enum Player {
        BLACK, WHITE
    }
}