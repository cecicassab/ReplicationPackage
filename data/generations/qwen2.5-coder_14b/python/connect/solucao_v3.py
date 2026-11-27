class ConnectGame:
    def __init__(self, board):
        self.board = [list(row.strip()) for row in board.strip().split('\n')]
        self.size = len(self.board)
        self.player_sides = {'O': ('top', 'bottom'), 'X': ('left', 'right')}

    def get_winner(self):
        for player, sides in self.player_sides.items():
            if self.has_path(player, sides):
                return player
        return None

    def has_path(self, player, sides):
        visited = set()
        start_positions = self.get_start_positions(player, sides)

        for start in start_positions:
            if self.dfs(start, player, visited):
                return True
        return False

    def get_start_positions(self, player, sides):
        positions = []
        if 'top' in sides:
            positions.extend([(0, col) for col in range(self.size) if self.board[0][col] == player])
        if 'bottom' in sides:
            positions.extend([(self.size - 1, col) for col in range(self.size) if self.board[self.size - 1][col] == player])
        if 'left' in sides:
            positions.extend([(row, 0) for row in range(self.size) if self.board[row][0] == player])
        if 'right' in sides:
            positions.extend([(row, self.size - 1) for row in range(self.size) if self.board[row][self.size - 1] == player])
        return positions

    def dfs(self, position, player, visited):
        if position in visited:
            return False
        visited.add(position)

        row, col = position
        if player == 'O' and row == self.size - 1:
            return True
        if player == 'X' and col == self.size - 1:
            return True

        directions = [(-1, 0), (1, 0), (0, -1), (0, 1), (-1, 1), (1, -1)]
        for dr, dc in directions:
            new_row, new_col = row + dr, col + dc
            if 0 <= new_row < self.size and 0 <= new_col < self.size and self.board[new_row][new_col] == player:
                if self.dfs((new_row, new_col), player, visited):
                    return True
        return False