import java.awt.Point;
import java.util.HashMap;
import java.util.HashSet;
import java.util.Map;
import java.util.Set;

class GoCounting {

    private final char[][] board;
    private final int rows;
    private final int cols;

    GoCounting(String board) {
        this.board = parseBoard(board);
        this.rows = board.length;
        this.cols = board[0].length;
    }

    Player getTerritoryOwner(int x, int y) {
        if (x < 0 || x >= rows || y < 0 || y >= cols || board[x][y] != ' ') {
            throw new IllegalArgumentException("Invalid coordinates");
        }
        Set<Point> territory = new HashSet<>();
        Set<Point> visited = new HashSet<>();
        dfs(x, y, territory, visited, board[x][y]);
        return territory.isEmpty() ? null : determineOwner(territory);
    }

    Set<Point> getTerritory(int x, int y) {
        if (x < 0 || x >= rows || y < 0 || y >= cols || board[x][y] != ' ') {
            throw new IllegalArgumentException("Invalid coordinates");
        }
        Set<Point> territory = new HashSet<>();
        Set<Point> visited = new HashSet<>();
        dfs(x, y, territory, visited, board[x][y]);
        return territory;
    }

    Map<Player, Set<Point>> getTerritories() {
        Map<Player, Set<Point>> territories = new HashMap<>();
        Set<Point> visited = new HashSet<>();
        for (int i = 0; i < rows; i++) {
            for (int j = 0; j < cols; j++) {
                if (board[i][j] == ' ' && !visited.contains(new Point(i, j))) {
                    Set<Point> territory = new HashSet<>();
                    dfs(i, j, territory, visited, board[i][j]);
                    Player owner = determineOwner(territory);
                    territories.computeIfAbsent(owner, k -> new HashSet<>()).addAll(territory);
                }
            }
        }
        return territories;
    }

    private char[][] parseBoard(String board) {
        return board.split("\n").stream()
                .map(s -> s.trim().toCharArray())
                .toArray(char[][]::new);
    }

    private void dfs(int x, int y, Set<Point> territory, Set<Point> visited, char color) {
        if (x < 0 || x >= rows || y < 0 || y >= cols || board[x][y] != color || visited.contains(new Point(x, y))) {
            return;
        }
        territory.add(new Point(x, y));
        visited.add(new Point(x, y));
        dfs(x + 1, y, territory, visited, color);
        dfs(x - 1, y, territory, visited, color);
        dfs(x, y + 1, territory, visited, color);
        dfs(x, y - 1, territory, visited, color);
    }

    private Player determineOwner(Set<Point> territory) {
        Map<Player, Integer> counts = new HashMap<>();
        for (Point point : territory) {
            int x = point.x;
            int y = point.y;
            if (x > 0 && board[x - 1][y] != ' ') {
                counts.merge(Player.fromChar(board[x - 1][y]), 1, Integer::sum);
            }
            if (x < rows - 1 && board[x + 1][y] != ' ') {
                counts.merge(Player.fromChar(board[x + 1][y]), 1, Integer::sum);
            }
            if (y > 0 && board[x][y - 1] != ' ') {
                counts.merge(Player.fromChar(board[x][y - 1]), 1, Integer::sum);
            }
            if (y < cols - 1 && board[x][y + 1] != ' ') {
                counts.merge(Player.fromChar(board[x][y + 1]), 1, Integer::sum);
            }
        }
        return counts.isEmpty() ? Player.NONE : counts.entrySet().stream()
                .max(Map.Entry.comparingByValue())
                .get()
                .getKey();
    }

    enum Player {
        BLACK('B'),
        WHITE('W'),
        NONE(' ');

        private final char symbol;

        Player(char symbol) {
            this.symbol = symbol;
        }

        static Player fromChar(char c) {
            for (Player player : Player.values()) {
                if (player.symbol == c) {
                    return player;
                }
            }
            throw new IllegalArgumentException("Invalid player symbol");
        }
    }
}