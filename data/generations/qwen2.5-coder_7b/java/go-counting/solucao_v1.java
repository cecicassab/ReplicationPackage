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
        this.rows = lines.length;
        this.cols = lines[0].length();
        this.board = new char[rows][cols];
        for (int i = 0; i < rows; i++) {
            for (int j = 0; j < cols; j++) {
                this.board[i][j] = lines[i].charAt(j);
            }
        }
    }

    Player getTerritoryOwner(int x, int y) {
        if (x < 0 || x >= rows || y < 0 || y >= cols || board[x][y] != 'O') {
            return null;
        }
        Set<Point> territory = new HashSet<>();
        Set<Point> visited = new HashSet<>();
        dfs(x, y, territory, visited, board[x][y]);
        return territory.size() > 0 ? Player.valueOf("PLAYER_" + board[x][y]) : null;
    }

    Set<Point> getTerritory(int x, int y) {
        if (x < 0 || x >= rows || y < 0 || y >= cols || board[x][y] != 'O') {
            return new HashSet<>();
        }
        Set<Point> territory = new HashSet<>();
        Set<Point> visited = new HashSet<>();
        dfs(x, y, territory, visited, board[x][y]);
        return territory;
    }

    Map<Player, Set<Point>> getTerritories() {
        Map<Player, Set<Point>> territories = new HashMap<>();
        for (int i = 0; i < rows; i++) {
            for (int j = 0; j < cols; j++) {
                if (board[i][j] == 'O') {
                    Set<Point> territory = new HashSet<>();
                    Set<Point> visited = new HashSet<>();
                    dfs(i, j, territory, visited, board[i][j]);
                    Player owner = territory.size() > 0 ? Player.valueOf("PLAYER_" + board[i][j]) : null;
                    if (owner != null) {
                        territories.computeIfAbsent(owner, k -> new HashSet<>()).addAll(territory);
                    }
                }
            }
        }
        return territories;
    }

    private void dfs(int x, int y, Set<Point> territory, Set<Point> visited, char color) {
        if (x < 0 || x >= rows || y < 0 || y >= cols || visited.contains(new Point(x, y)) || board[x][y] != color) {
            return;
        }
        territory.add(new Point(x, y));
        visited.add(new Point(x, y));
        dfs(x + 1, y, territory, visited, color);
        dfs(x - 1, y, territory, visited, color);
        dfs(x, y + 1, territory, visited, color);
        dfs(x, y - 1, territory, visited, color);
    }

    enum Player {
        PLAYER_O, PLAYER_I
    }
}