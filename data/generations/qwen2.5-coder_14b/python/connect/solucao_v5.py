class ConnectGame:
    def __init__(self, board):
        self.board = [list(row.strip()) for row in board.split('\n') if row.strip()]
        self.size = len(self.board)
        self.player_sides = {
            'O': [(0, col) for col in range(self.size)],
            'X': [(row, 0) for row in range(self.size)]
        }

    def get_winner(self):
        for player, start_positions in self.player_sides.items():
            visited = set()
            for position in start_positions:
                if self._dfs(position, player, visited):
                    return player
        return None

    def _dfs(self, position, player, visited):
        stack = [position]
        while stack:
            row, col = stack.pop()
            if (row, col) in visited:
                continue
            visited.add((row, col))
            if self._is_goal(row, col, player):
                return True
            for dr, dc in [(-1, 0), (1, 0), (0, -1), (0, 1), (-1, 1), (1, -1)]:
                new_row, new_col = row + dr, col + dc
                if 0 <= new_row < self.size and 0 <= new_col < self.size and self.board[new_row][new_col] == player:
                    stack.append((new_row, new_col))
        return False

    def _is_goal(self, row, col, player):
        if player == 'O':
            return col == self.size - 1
        elif player == 'X':
            return row == self.size - 1
        return False