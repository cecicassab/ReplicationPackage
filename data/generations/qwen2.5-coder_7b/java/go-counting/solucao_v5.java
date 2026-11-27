import java.awt.Point;
import java.util.HashMap;
import java.util.HashSet;
import java.util.Map;
import java.util.Set;

class GoCounting {

    private char[][] board;
    private int rows;
    private int cols;

    GoCounting(String board) {
        String[] lines = board.split("\n");
        rows = lines.length;
        cols = lines[0].length();
        this.board = new char[rows][cols];
        for (int i = 0; i < rows; i++) {
            for (int j = 0; j < cols; j++) {
                this.board[i][j] = lines[i].charAt(j);
            }
        }
    }

    Player getTerritoryOwner(int x, int y) {
        Set<Point> territory = getTerritory(x, y);
        if (territory.isEmpty()) {
            return null;
        }
        char firstStone = board[territory.iterator().next().x][territory.iterator().next().y];
        for (Point point : territory) {
            if (board[point.x][point.y] != firstStone) {
                return null;
            }
        }
        return firstStone == 'O' ? Player.BLACK : Player.WHITE;
    }

    Set<Point> getTerritory(int x, int y) {
        Set<Point> territory = new HashSet<>();
        if (x < 0 || x >= rows || y < 0 || y >= cols || board[x][y] != 'I') {
            return territory;
        }
        territory.add(new Point(x, y));
        board[x][y] = 'T'; // Temporary mark to avoid revisiting
        territory.addAll(getTerritory(x + 1, y));
        territory.addAll(getTerritory(x - 1, y));
        territory.addAll(getTerritory(x, y + 1));
        territory.addAll(getTerritory(x, y - 1));
        return territory;
    }

    Map<Player, Set<Point>> getTerritories() {
        Map<Player, Set<Point>> territories = new HashMap<>();
        for (int i = 0; i < rows; i++) {
            for (int j = 0; j < cols; j++) {
                if (board[i][j] == 'I') {
                    Set<Point> territory = getTerritory(i, j);
                    if (!territory.isEmpty()) {
                        Player owner = getTerritoryOwner(i, j);
                        if (owner != null) {
                            territories.computeIfAbsent(owner, k -> new HashSet<>()).addAll(territory);
                        }
                    }
                }
            }
        }
        return territories;
    }

    enum Player {
        BLACK, WHITE
    }
}