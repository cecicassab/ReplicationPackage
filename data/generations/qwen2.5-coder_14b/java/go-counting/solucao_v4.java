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

    private boolean isStone(char c) {
        return c == Player.BLACK.getSymbol() || c == Player.WHITE.getSymbol();
    }

    private boolean isEnemy(char c, char player) {
        return c != player && isStone(c);
    }

    private Set<Point> getTerritory(int x, int y) {
        Set<Point> territory = new HashSet<>();
        Queue<Point> queue = new LinkedList<>();
        queue.add(new Point(x, y));
        territory.add(new Point(x, y));

        while (!queue.isEmpty()) {
            Point current = queue.poll();
            int cx = current.x;
            int cy = current.y;

            for (int[] dir : new int[][]{{-1, 0}, {1, 0}, {0, -1}, {0, 1}}) {
                int nx = cx + dir[0];
                int ny = cy + dir[1];

                if (isValid(nx, ny) && !territory.contains(new Point(nx, ny))) {
                    if (board[nx][ny] == '.') {
                        territory.add(new Point(nx, ny));
                        queue.add(new Point(nx, ny));
                    } else if (isEnemy(board[nx][ny], board[x][y])) {
                        territory.clear();
                        return territory;
                    }
                }
            }
        }

        return territory;
    }

    public Player getTerritoryOwner(int x, int y) {
        if (!isValid(x, y) || board[x][y] != '.') {
            return Player.NONE;
        }

        Set<Point> territory = getTerritory(x, y);
        if (territory.isEmpty()) {
            return Player.NONE;
        }

        for (Point point : territory) {
            int px = point.x;
            int py = point.y;
            for (int[] dir : new int[][]{{-1, 0}, {1, 0}, {0, -1}, {0, 1}}) {
                int nx = px + dir[0];
                int ny = py + dir[1];
                if (isValid(nx, ny) && isStone(board[nx][ny])) {
                    return Player.fromSymbol(board[nx][ny]);
                }
            }
        }

        return Player.NONE;
    }

    public Map<Player, Set<Point>> getTerritories() {
        Map<Player, Set<Point>> territories = new HashMap<>();
        boolean[][] visited = new boolean[rows][cols];

        for (int i = 0; i < rows; i++) {
            for (int j = 0; j < cols; j++) {
                if (board[i][j] == '.' && !visited[i][j]) {
                    Set<Point> territory = getTerritory(i, j);
                    if (!territory.isEmpty()) {
                        Player owner = getTerritoryOwner(i, j);
                        if (owner != Player.NONE) {
                            territories.computeIfAbsent(owner, k -> new HashSet<>()).addAll(territory);
                        }
                    }
                    for (Point point : territory) {
                        visited[point.x][point.y] = true;
                    }
                }
            }
        }

        return territories;
    }
}