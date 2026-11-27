class ConnectGame:
    def __init__(self, board):
        self.board = [list(row) for row in board.split('\n') if row]
        self.size = len(self.board)
        self.player_to_side = {'O': 0, 'X': 1}
        self.sides = {0: 'top', 1: 'bottom', 2: 'left', 3: 'right'}
        self.directions = [(-1, 0), (1, 0), (0, -1), (0, 1), (-1, 1), (1, -1)]

    def get_winner(self):
        for player, side in self.player_to_side.items():
            if self._has_connection(player, side):
                return player
        return None

    def _has_connection(self, player, side):
        start_positions = []
        if side == 0:  # top
            start_positions = [(0, col) for col in range(self.size)]
        elif side == 1:  # bottom
            start_positions = [(self.size - 1, col) for col in range(self.size)]
        elif side == 2:  # left
            start_positions = [(row, 0) for row in range(self.size)]
        elif side == 3:  # right
            start_positions = [(row, self.size - 1) for row in range(self.size)]

        visited = set()
        for start in start_positions:
            if start not in visited and self._dfs(start, player, side, visited):
                return True
        return False

    def _dfs(self, pos, player, side, visited):
        if pos in visited:
            return False
        visited.add(pos)
        if (side == 0 and pos[0] == 0) or (side == 1 and pos[0] == self.size - 1) or \
           (side == 2 and pos[1] == 0) or (side == 3 and pos[1] == self.size - 1):
            return True
        for dr, dc in self.directions:
            nr, nc = pos[0] + dr, pos[1] + dc
            if 0 <= nr < self.size and 0 <= nc < self.size and self.board[nr][nc] == player:
                if self._dfs((nr, nc), player, side, visited):
                    return True
        return False