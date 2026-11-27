import java.awt.Point;
import java.util.*;

enum Player {
    BLACK, WHITE, NONE
}

class GoCounting {

    private char[][] board;
    private int rows, cols;

    GoCounting(String board) {
        this.board = board.lines().map(String::toCharArray).toArray(char[][]::new);
        this.rows = board.length;
        this.cols = board[0].length;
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
        if (!isValidPoint(x, y) || board[x][y] != ' ') {
            return Player.NONE;
        }
        Set<Point> territory = new HashSet<>();
        Player owner = findTerritoryOwner(x, y, territory);
        if (owner == Player.NONE) {
            return Player.NONE;
        }
        for (Point p : territory) {
            board[p.x][p.y] = 'X'; // Mark as visited
        }
        return owner;
    }

    private Player findTerritoryOwner(int x, int y, Set<Point> territory) {
        if (!isValidPoint(x, y) || board[x][y] != ' ') {
            return Player.NONE;
        }
        territory.add(new Point(x, y));
        Player owner = Player.NONE;
        for (int[] dir : new int[][]{{-1, 0}, {1, 0}, {0, -1}, {0, 1}}) {
            int newX = x + dir[0];
            int newY = y + dir[1];
            if (isValidPoint(newX, newY)) {
                char neighbor = board[newX][newY];
                if (neighbor == 'B' || neighbor == 'W') {
                    if (owner == Player.NONE) {
                        owner = getStoneOwner(neighbor);
                    } else if (owner != getStoneOwner(neighbor)) {
                        return Player.NONE;
                    }
                } else if (neighbor == ' ') {
                    Player tempOwner = findTerritoryOwner(newX, newY, territory);
                    if (tempOwner == Player.NONE) {
                        return Player.NONE;
                    }
                    if (owner == Player.NONE) {
                        owner = tempOwner;
                    } else if (owner != tempOwner) {
                        return Player.NONE;
                    }
                }
            }
        }
        return owner;
    }

    private Set<Point> getTerritory(int x, int y) {
        Set<Point> territory = new HashSet<>();
        findTerritoryOwner(x, y, territory);
        return territory;
    }

    public Map<Player, Set<Point>> getTerritories() {
        Map<Player, Set<Point>> territories = new HashMap<>();
        for (int i = 0; i < rows; i++) {
            for (int j = 0; j < cols; j++) {
                if (board[i][j] == ' ') {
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