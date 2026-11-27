class ConnectGame:
    def __init__(self, board):
        self.board = [list(row.strip()) for row in board.split('\n') if row.strip()]
        self.size = len(self.board)
        self.player_sides = {'O': (0, self.size - 1), 'X': (0, self.size - 1)}

    def get_winner(self):
        for player, (start, end) in self.player_sides.items():
            if self.has_path(player, start, end):
                return player
        return None

    def has_path(self, player, start, end):
        visited = set()
        stack = [(start, i) for i in range(self.size) if self.board[start][i] == player]
        
        while stack:
            row, col = stack.pop()
            if (row, col) in visited:
                continue
            visited.add((row, col))
            
            if row == end:
                return True
            
            for dr, dc in [(-1, 0), (1, 0), (0, -1), (0, 1), (-1, 1), (1, -1)]:
                new_row, new_col = row + dr, col + dc
                if 0 <= new_row < self.size and 0 <= new_col < self.size and self.board[new_row][new_col] == player:
                    stack.append((new_row, new_col))
        
        return False