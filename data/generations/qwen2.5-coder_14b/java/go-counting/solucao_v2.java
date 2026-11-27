import java.awt.Point;
import java.util.*;

enum Player {
    BLACK, WHITE, NONE
}

class GoCounting {

    private char[][] board;
    private int rows, cols;

    GoCounting(String board) {
        this.board = board.lines().toArray(String[]::new);
        this.rows = board.length;
        this.cols = board[0].length();
    }

    private Player getStoneOwner(char stone) {
        switch (stone) {
            case 'B': return Player.BLACK;
            case 'W': return Player.WHITE;
            default: return Player.NONE;
        }
    }

    private boolean isValidPoint(int x, int y) {
        return x >= 0 && x < rows && y >= 0 && y < cols;
    }

    private Player getTerritoryOwner(int x, int y) {
        if (!isValidPoint(x, y) || board[x].charAt(y) != ' ') {
            return Player.NONE;
        }
        Set<Point> territory = new HashSet<>();
        Queue<Point> queue = new LinkedList<>();
        queue.add(new Point(x, y));
        territory.add(new Point(x, y));

        while (!queue.isEmpty()) {
            Point p = queue.poll();
            int[] dx = {-1, 1, 0, 0};
            int[] dy = {0, 0, -1, 1};

            for (int i = 0; i < 4; i++) {
                int nx = p.x + dx[i];
                int ny = p.y + dy[i];

                if (isValidPoint(nx, ny)) {
                    char neighbor = board[nx].charAt(ny);
                    if (neighbor == ' ') {
                        if (!territory.contains(new Point(nx, ny))) {
                            queue.add(new Point(nx, ny));
                            territory.add(new Point(nx, ny));
                        }
                    } else {
                        Player owner = getStoneOwner(neighbor);
                        if (owner != Player.NONE) {
                            if (territoryOwner == Player.NONE) {
                                territoryOwner = owner;
                            } else if (territoryOwner != owner) {
                                return Player.NONE;
                            }
                        }
                    }
                }
            }
        }
        return territoryOwner;
    }

    private Set<Point> getTerritory(int x, int y) {
        Set<Point> territory = new HashSet<>();
        Queue<Point> queue = new LinkedList<>();
        queue.add(new Point(x, y));
        territory.add(new Point(x, y));

        while (!queue.isEmpty()) {
            Point p = queue.poll();
            int[] dx = {-1, 1, 0, 0};
            int[] dy = {0, 0, -1, 1};

            for (int i = 0; i < 4; i++) {
                int nx = p.x + dx[i];
                int ny = p.y + dy[i];

                if (isValidPoint(nx, ny) && board[nx].charAt(ny) == ' ') {
                    if (!territory.contains(new Point(nx, ny))) {
                        queue.add(new Point(nx, ny));
                        territory.add(new Point(nx, ny));
                    }
                }
            }
        }
        return territory;
    }

    Map<Player, Set<Point>> getTerritories() {
        Map<Player, Set<Point>> territories = new HashMap<>();
        for (int i = 0; i < rows; i++) {
            for (int j = 0; j < cols; j++) {
                if (board[i].charAt(j) == ' ') {
                    Player owner = getTerritoryOwner(i, j);
                    if (owner != Player.NONE) {
                        territories.computeIfAbsent(owner, k -> new HashSet<>()).addAll(getTerritory(i, j));
                    }
                }
            }
        }
        return territories;
    }
}