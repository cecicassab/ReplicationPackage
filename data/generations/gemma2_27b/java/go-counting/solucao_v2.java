import java.awt.Point;
import java.util.HashMap;
import java.util.HashSet;
import java.util.Map;
import java.util.Set;

enum Player {
    BLACK, WHITE, EMPTY
}

class GoCounting {

    private Player[][] board;
    private int size;

    GoCounting(String board) {
        String[] rows = board.split("\n");
        this.size = rows.length;
        this.board = new Player[size][size];
        for (int y = 0; y < size; y++) {
            for (int x = 0; x < size; x++) {
                if (rows[y].charAt(x) == 'O') {
                    this.board[y][x] = Player.BLACK;
                } else if (rows[y].charAt(x) == 'X') {
                    this.board[y][x] = Player.WHITE;
                } else {
                    this.board[y][x] = Player.EMPTY;
                }
            }
        }
    }

    Player getTerritoryOwner(int x, int y) {
        if (x < 0 || x >= size || y < 0 || y >= size) {
            return Player.EMPTY;
        }
        return getTerritory(x, y).isEmpty() ? Player.EMPTY : getTerritoryOwner(getTerritory(x, y));
    }

    Set<Point> getTerritory(int x, int y) {
        Set<Point> territory = new HashSet<>();
        if (board[y][x] != Player.EMPTY) {
            return territory;
        }
        exploreTerritory(x, y, territory);
        return territory;
    }

    private void exploreTerritory(int x, int y, Set<Point> territory) {
        if (x < 0 || x >= size || y < 0 || y >= size || board[y][x] != Player.EMPTY) {
            return;
        }
        territory.add(new Point(x, y));
        exploreTerritory(x + 1, y, territory);
        exploreTerritory(x - 1, y, territory);
        exploreTerritory(x, y + 1, territory);
        exploreTerritory(x, y - 1, territory);
    }

    private Player getTerritoryOwner(Set<Point> territory) {
        for (Point p : territory) {
            if (p.x > 0 && board[p.y][p.x - 1] == Player.BLACK) {
                return Player.BLACK;
            }
            if (p.x < size - 1 && board[p.y][p.x + 1] == Player.BLACK) {
                return Player.BLACK;
            }
            if (p.y > 0 && board[p.y - 1][p.x] == Player.BLACK) {
                return Player.BLACK;
            }
            if (p.y < size - 1 && board[p.y + 1][p.x] == Player.BLACK) {
                return Player.BLACK;
            }
            if (p.x > 0 && board[p.y][p.x - 1] == Player.WHITE) {
                return Player.WHITE;
            }
            if (p.x < size - 1 && board[p.y][p.x + 1] == Player.WHITE) {
                return Player.WHITE;
            }
            if (p.y > 0 && board[p.y - 1][p.x] == Player.WHITE) {
                return Player.WHITE;
            }
            if (p.y < size - 1 && board[p.y + 1][p.x] == Player.WHITE) {
                return Player.WHITE;
            }
        }
        return Player.EMPTY;
    }

    Map<Player, Set<Point>> getTerritories() {
        Map<Player, Set<Point>> territories = new HashMap<>();
        territories.put(Player.BLACK, new HashSet<>());
        territories.put(Player.WHITE, new HashSet<>());
        for (int y = 0; y < size; y++) {
            for (int x = 0; x < size; x++) {
                if (board[y][x] == Player.EMPTY) {
                    Set<Point> territory = getTerritory(x, y);
                    Player owner = getTerritoryOwner(territory);
                    if (owner != Player.EMPTY) {
                        territories.get(owner).addAll(territory);
                    }
                }
            }
        }
        return territories;
    }
}