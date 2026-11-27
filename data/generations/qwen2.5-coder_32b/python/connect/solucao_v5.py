class ConnectGame:
    def __init__(self, board):
        self.board = [list(row.strip()) for row in board.strip().split('\n')]
        self.size = len(self.board)

    def get_winner(self):
        if self._has_winner('O'):
            return 'O'
        if self._has_winner('X'):
            return 'X'
        return ''

    def _has_winner(self, player):
        if player == 'O':
            visited = set()
            for row in range(self.size):
                if self.board[row][0] == player and (row, 0) not in visited:
                    if self._dfs(row, 0, player, visited, is_horizontal=False):
                        return True
        elif player == 'X':
            visited = set()
            for col in range(self.size):
                if self.board[0][col] == player and (0, col) not in visited:
                    if self._dfs(0, col, player, visited, is_horizontal=True):
                        return True
        return False

    def _dfs(self, row, col, player, visited, is_horizontal):
        if (row, col) in visited:
            return False
        visited.add((row, col))

        if is_horizontal and col == self.size - 1:
            return True
        if not is_horizontal and row == self.size - 1:
            return True

        directions = [
            (0, 1), (1, 0), (1, -1), (0, -1), (-1, 0), (-1, 1)
        ] if is_horizontal else [
            (1, 0), (1, 1), (0, 1), (-1, 1), (-1, 0), (0, -1)
        ]

        for dr, dc in directions:
            new_row, new_col = row + dr, col + dc
            if 0 <= new_row < self.size and 0 <= new_col < self.size and self.board[new_row][new_col] == player:
                if self._dfs(new_row, new_col, player, visited, is_horizontal):
                    return True
        return False