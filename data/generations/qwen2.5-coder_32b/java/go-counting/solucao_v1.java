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
                    return null;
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
                addNeighborsToQueue(queue, visited, current.x, current.y);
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

    private boolean isValidPoint(int x, int y) {
        return x >= 0 && x < width && y >= 0 && y < height;
    }

    private void addNeighborsToQueue(Queue<Point> queue, Set<Point> visited, int x, int y) {
        addIfValid(queue, visited, x + 1, y);
        addIfValid(queue, visited, x - 1, y);
        addIfValid(queue, visited, x, y + 1);
        addIfValid(queue, visited, x, y - 1);
    }

    private void addIfValid(Queue<Point> queue, Set<Point> visited, int x, int y) {
        if (isValidPoint(x, y) && !visited.contains(new Point(x, y))) {
            queue.add(new Point(x, y));
            visited.add(new Point(x, y));
        }
    }

    private Player getOwnerOfNeighbor(int x, int y) {
        if (isValidPoint(x + 1, y) && board[y][x + 1] == 'B') return Player.BLACK;
        if (isValidPoint(x - 1, y) && board[y][x - 1] == 'B') return Player.BLACK;
        if (isValidPoint(x, y + 1) && board[y + 1][x] == 'B') return Player.BLACK;
        if (isValidPoint(x, y - 1) && board[y - 1][x] == 'B') return Player.BLACK;
        if (isValidPoint(x + 1, y) && board[y][x + 1] == 'W') return Player.WHITE;
        if (isValidPoint(x - 1, y) && board[y][x - 1] == 'W') return Player.WHITE;
        if (isValidPoint(x, y + 1) && board[y + 1][x] == 'W') return Player.WHITE;
        if (isValidPoint(x, y - 1) && board[y - 1][x] == 'W') return Player.WHITE;
        return null;
    }

    enum Player {
        BLACK, WHITE
    }
}