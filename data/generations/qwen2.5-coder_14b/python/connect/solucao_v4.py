class ConnectGame:
    def __init__(self, board):
        self.board = [list(row.strip()) for row in board.split('\n') if row.strip()]
        self.size = len(self.board)
        self.player_sides = {
            'O': [(0, i) for i in range(self.size)],
            'X': [(i, 0) for i in range(self.size)]
        }

    def get_winner(self):
        for player, start_positions in self.player_sides.items():
            if self.has_path(player, start_positions):
                return player
        return None

    def has_path(self, player, start_positions):
        visited = set()
        queue = start_positions

        while queue:
            x, y = queue.pop(0)
            if (x, y) in visited:
                continue
            visited.add((x, y))

            if self.is_goal(player, x, y):
                return True

            for dx, dy in [(-1, 0), (1, 0), (0, -1), (0, 1), (-1, 1), (1, -1)]:
                nx, ny = x + dx, y + dy
                if 0 <= nx < self.size and 0 <= ny < self.size and self.board[nx][ny] == player:
                    queue.append((nx, ny))

        return False

    def is_goal(self, player, x, y):
        if player == 'O':
            return y == self.size - 1
        elif player == 'X':
            return x == self.size - 1
        return False