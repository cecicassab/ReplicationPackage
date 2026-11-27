import java.awt.Point;
import java.util.*;

class GoCounting {

    private char[][] board;
    private int rows, cols;

    GoCounting(String board) {
        this.board = board.lines().map(String::toCharArray).toArray(char[][]::new);
        this.rows = board.length;
        this.cols = board[0].length;
    }

    enum Player {
        BLACK('B'), WHITE('W'), NONE(' ');

        private final char symbol;

        Player(char symbol) {
            this.symbol = symbol;
        }

        public char getSymbol() {
            return symbol;
        }

        public static Player fromSymbol(char symbol) {
            for (Player player : Player.values()) {
                if (player.getSymbol() == symbol) {
                    return player;
                }
            }
            return NONE;
        }
    }

    private boolean isValid(int x, int y) {
        return x >= 0 && x < rows && y >= 0 && y < cols;
    }

    private boolean isTerritory(int x, int y, Player player, Set<Point> territory) {
        if (!isValid(x, y) || board[x][y] != ' ') {
            return false;
        }
        territory.add(new Point(x, y));
        boolean result = true;
        for (int[] dir : new int[][]{{-1, 0}, {1, 0}, {0, -1}, {0, 1}}) {
            int nx = x + dir[0], ny = y + dir[1];
            if (isValid(nx, ny) && board[nx][ny] == ' ') {
                if (!territory.contains(new Point(nx, ny))) {
                    result &= isTerritory(nx, ny, player, territory);
                }
            } else if (isValid(nx, ny) && board[nx][ny] != player.getSymbol()) {
                result = false;
            }
        }
        return result;
    }

    public Player getTerritoryOwner(int x, int y) {
        if (!isValid(x, y) || board[x][y] != ' ') {
            return Player.NONE;
        }
        Set<Point> territory = new HashSet<>();
        if (isTerritory(x, y, Player.BLACK, territory)) {
            return Player.BLACK;
        } else if (isTerritory(x, y, Player.WHITE, territory)) {
            return Player.WHITE;
        }
        return Player.NONE;
    }

    public Set<Point> getTerritory(int x, int y) {
        Set<Point> territory = new HashSet<>();
        if (isTerritory(x, y, Player.BLACK, territory)) {
            return territory;
        } else if (isTerritory(x, y, Player.WHITE, territory)) {
            return territory;
        }
        return Collections.emptySet();
    }

    public Map<Player, Set<Point>> getTerritories() {
        Map<Player, Set<Point>> territories = new HashMap<>();
        boolean[][] visited = new boolean[rows][cols];
        for (int i = 0; i < rows; i++) {
            for (int j = 0; j < cols; j++) {
                if (board[i][j] == ' ' && !visited[i][j]) {
                    Set<Point> territory = new HashSet<>();
                    if (isTerritory(i, j, Player.BLACK, territory)) {
                        territories.computeIfAbsent(Player.BLACK, k -> new HashSet<>()).addAll(territory);
                    } else if (isTerritory(i, j, Player.WHITE, territory)) {
                        territories.computeIfAbsent(Player.WHITE, k -> new HashSet<>()).addAll(territory);
                    }
                    for (Point p : territory) {
                        visited[p.x][p.y] = true;
                    }
                }
            }
        }
        return territories;
    }
}