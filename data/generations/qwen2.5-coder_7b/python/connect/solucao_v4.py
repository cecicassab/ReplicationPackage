class ConnectGame:
    def __init__(self, board):
        self.board = [list(row) for row in board.split('\n') if row]
        self.size = len(self.board)
        self.directions = [(-1, 0), (-1, 1), (0, 1), (1, 1), (1, 0), (1, -1)]

    def get_winner(self):
        if self._check_winner('O'):
            return 'O'
        if self._check_winner('X'):
            return 'X'
        return None

    def _check_winner(self, player):
        visited = [[False] * self.size for _ in range(self.size)]
        for i in range(self.size):
            if player == 'O' and self._dfs(i, 0, player, visited, 1, 0):
                return True
            if player == 'X' and self._dfs(0, i, player, visited, 0, 1):
                return True
        return False

    def _dfs(self, x, y, player, visited, dx, dy):
        if x < 0 or x >= self.size or y < 0 or y >= self.size or visited[x][y] or self.board[x][y] != player:
            return False
        if (player == 'O' and x == self.size - 1) or (player == 'X' and y == self.size - 1):
            return True
        visited[x][y] = True
        for dx, dy in self.directions:
            if self._dfs(x + dx, y + dy, player, visited, dx, dy):
                return True
        return False