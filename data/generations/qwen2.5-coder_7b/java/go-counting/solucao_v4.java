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
        this.board = new char[board.length()][];
        this.rows = board.length;
        this.cols = board[0].length();
        for (int i = 0; i < rows; i++) {
            this.board[i] = board[i].toCharArray();
        }
    }

    Player getTerritoryOwner(int x, int y) {
        if (x < 0 || x >= rows || y < 0 || y >= cols || board[x][y] != 'O') {
            return null;
        }
        Set<Point> territory = new HashSet<>();
        territory.add(new Point(x, y));
        Set<Point> visited = new HashSet<>();
        visited.add(new Point(x, y));
        dfs(x, y, territory, visited);
        return determineOwner(territory);
    }

    Set<Point> getTerritory(int x, int y) {
        if (x < 0 || x >= rows || y < 0 || y >= cols || board[x][y] != 'O') {
            return new HashSet<>();
        }
        Set<Point> territory = new HashSet<>();
        territory.add(new Point(x, y));
        Set<Point> visited = new HashSet<>();
        visited.add(new Point(x, y));
        dfs(x, y, territory, visited);
        return territory;
    }

    Map<Player, Set<Point>> getTerritories() {
        Map<Player, Set<Point>> territories = new HashMap<>();
        Set<Point> visited = new HashSet<>();
        for (int i = 0; i < rows; i++) {
            for (int j = 0; j < cols; j++) {
                if (board[i][j] == 'O' && !visited.contains(new Point(i, j))) {
                    Set<Point> territory = new HashSet<>();
                    territory.add(new Point(i, j));
                    visited.add(new Point(i, j));
                    dfs(i, j, territory, visited);
                    Player owner = determineOwner(territory);
                    territories.putIfAbsent(owner, new HashSet<>());
                    territories.get(owner).addAll(territory);
                }
            }
        }
        return territories;
    }

    private void dfs(int x, int y, Set<Point> territory, Set<Point> visited) {
        int[] dx = {0, 0, 1, -1};
        int[] dy = {1, -1, 0, 0};
        for (int k = 0; k < 4; k++) {
            int nx = x + dx[k];
            int ny = y + dy[k];
            if (nx >= 0 && nx < rows && ny >= 0 && ny < cols && !visited.contains(new Point(nx, ny))) {
                if (board[nx][ny] == 'O') {
                    territory.add(new Point(nx, ny));
                    visited.add(new Point(nx, ny));
                    dfs(nx, ny, territory, visited);
                }
            }
        }
    }

    private Player determineOwner(Set<Point> territory) {
        Map<Player, Integer> count = new HashMap<>();
        count.put(Player.BLACK, 0);
        count.put(Player.WHITE, 0);
        for (Point p : territory) {
            int x = (int) p.getX();
            int y = (int) p.getY();
            if (x > 0 && board[x - 1][y] == 'O') {
                count.put(Player.BLACK, count.get(Player.BLACK) + 1);
            }
            if (x < rows - 1 && board[x + 1][y] == 'O') {
                count.put(Player.BLACK, count.get(Player.BLACK) + 1);
            }
            if (y > 0 && board[x][y - 1] == 'O') {
                count.put(Player.BLACK, count.get(Player.BLACK) + 1);
            }
            if (y < cols - 1 && board[x][y + 1] == 'O') {
                count.put(Player.BLACK, count.get(Player.BLACK) + 1);
            }
            if (x > 0 && board[x - 1][y] == 'I') {
                count.put(Player.WHITE, count.get(Player.WHITE) + 1);
            }
            if (x < rows - 1 && board[x + 1][y] == 'I') {
                count.put(Player.WHITE, count.get(Player.WHITE) + 1);
            }
            if (y > 0 && board[x][y - 1] == 'I') {
                count.put(Player.WHITE, count.get(Player.WHITE) + 1);
            }
            if (y < cols - 1 && board[x][y + 1] == 'I') {
                count.put(Player.WHITE, count.get(Player.WHITE) + 1);
            }
        }
        return count.get(Player.BLACK) > count.get(Player.WHITE) ? Player.BLACK : Player.WHITE;
    }

    enum Player {
        BLACK, WHITE
    }
}