class ConnectGame:
    def __init__(self, board):
        self.board = [list(row) for row in board.split('\n') if row]
        self.size = len(self.board)
        self.player_to_side = {'O': 0, 'X': 1}
        self.sides = {0: 'top', 1: 'bottom', 2: 'left', 3: 'right'}
        self.directions = [(-1, 0), (1, 0), (0, -1), (0, 1), (-1, 1), (1, -1)]

    def get_winner(self):
        for player, side in self.player_to_side.items():
            if self.check_connection(player, side):
                return player
        return None

    def check_connection(self, player, side):
        visited = [[False] * self.size for _ in range(self.size)]
        start_cells = []
        if side == 0:
            start_cells = [(0, col) for col in range(self.size) if self.board[0][col] == player]
        elif side == 1:
            start_cells = [(self.size - 1, col) for col in range(self.size) if self.board[self.size - 1][col] == player]
        elif side == 2:
            start_cells = [(row, 0) for row in range(self.size) if self.board[row][0] == player]
        elif side == 3:
            start_cells = [(row, self.size - 1) for row in range(self.size) if self.board[row][self.size - 1] == player]

        for start_cell in start_cells:
            if self.dfs(start_cell, player, visited, side):
                return True
        return False

    def dfs(self, cell, player, visited, side):
        row, col = cell
        if visited[row][col]:
            return False
        visited[row][col] = True

        if (side == 0 and row == self.size - 1) or (side == 1 and row == 0) or (side == 2 and col == self.size - 1) or (side == 3 and col == 0):
            return True

        for dr, dc in self.directions:
            nr, nc = row + dr, col + dc
            if 0 <= nr < self.size and 0 <= nc < self.size and self.board[nr][nc] == player:
                if self.dfs((nr, nc), player, visited, side):
                    return True
        return False