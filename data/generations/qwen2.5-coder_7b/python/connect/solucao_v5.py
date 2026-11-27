class ConnectGame:
    def __init__(self, board):
        self.board = [list(row) for row in board.split('\n') if row]
        self.size = len(self.board)
        self.player_to_side = {'O': 0, 'X': 1}
        self.sides = [[0] * self.size for _ in range(2)]
        self.directions = [(-1, 0), (1, 0), (0, -1), (0, 1), (-1, 1), (1, -1)]

    def get_winner(self):
        for player, side in self.player_to_side.items():
            if self._check_connection(side):
                return player
        return None

    def _check_connection(self, side):
        visited = [[False] * self.size for _ in range(self.size)]
        for i in range(self.size):
            if side == 0 and self.board[0][i] == 'O' and not visited[0][i]:
                if self._dfs(0, i, side, visited):
                    return True
            if side == 1 and self.board[i][0] == 'X' and not visited[i][0]:
                if self._dfs(i, 0, side, visited):
                    return True
        return False

    def _dfs(self, x, y, side, visited):
        if x < 0 or x >= self.size or y < 0 or y >= self.size or visited[x][y] or self.board[x][y] != ('O' if side == 0 else 'X'):
            return False
        visited[x][y] = True
        if side == 0 and x == self.size - 1:
            return True
        if side == 1 and y == self.size - 1:
            return True
        for dx, dy in self.directions:
            if self._dfs(x + dx, y + dy, side, visited):
                return True
        return False