import java.awt.Point;
import java.util.*;

enum Player {
    BLACK, WHITE, NONE
}

class GoCounting {

    private char[][] board;
    private int rows, cols;

    GoCounting(String board) {
        this.board = parseBoard(board);
        this.rows = board.split("\n").length;
        this.cols = board.split("\n")[0].length();
    }

    private char[][] parseBoard(String board) {
        String[] lines = board.split("\n");
        char[][] result = new char[lines.length][];
        for (int i = 0; i < lines.length; i++) {
            result[i] = lines[i].toCharArray();
        }
        return result;
    }

    Player getTerritoryOwner(int x, int y) {
        if (x < 0 || x >= rows || y < 0 || y >= cols || board[x][y] != ' ') {
            return Player.NONE;
        }
        Set<Point> territory = new HashSet<>();
        Queue<Point> queue = new LinkedList<>();
        queue.add(new Point(x, y));
        territory.add(new Point(x, y));

        while (!queue.isEmpty()) {
            Point p = queue.poll();
            for (Point neighbor : getNeighbors(p.x, p.y)) {
                if (!territory.contains(neighbor)) {
                    if (board[neighbor.x][neighbor.y] == ' ') {
                        territory.add(neighbor);
                        queue.add(neighbor);
                    } else if (board[neighbor.x][neighbor.y] == 'O') {
                        return Player.BLACK;
                    } else if (board[neighbor.x][neighbor.y] == 'I') {
                        return Player.WHITE;
                    }
                }
            }
        }

        return Player.NONE;
    }

    Set<Point> getTerritory(int x, int y) {
        Set<Point> territory = new HashSet<>();
        Queue<Point> queue = new LinkedList<>();
        queue.add(new Point(x, y));
        territory.add(new Point(x, y));

        while (!queue.isEmpty()) {
            Point p = queue.poll();
            for (Point neighbor : getNeighbors(p.x, p.y)) {
                if (!territory.contains(neighbor)) {
                    if (board[neighbor.x][neighbor.y] == ' ') {
                        territory.add(neighbor);
                        queue.add(neighbor);
                    }
                }
            }
        }

        return territory;
    }

    Map<Player, Set<Point>> getTerritories() {
        Map<Player, Set<Point>> territories = new HashMap<>();
        territories.put(Player.BLACK, new HashSet<>());
        territories.put(Player.WHITE, new HashSet<>());

        for (int i = 0; i < rows; i++) {
            for (int j = 0; j < cols; j++) {
                if (board[i][j] == ' ') {
                    Player owner = getTerritoryOwner(i, j);
                    if (owner != Player.NONE) {
                        Set<Point> territory = getTerritory(i, j);
                        territories.get(owner).addAll(territory);
                    }
                }
            }
        }

        return territories;
    }

    private List<Point> getNeighbors(int x, int y) {
        List<Point> neighbors = new ArrayList<>();
        if (x > 0) neighbors.add(new Point(x - 1, y));
        if (x < rows - 1) neighbors.add(new Point(x + 1, y));
        if (y > 0) neighbors.add(new Point(x, y - 1));
        if (y < cols - 1) neighbors.add(new Point(x, y + 1));
        return neighbors;
    }
}