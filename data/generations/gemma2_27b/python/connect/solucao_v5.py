class ConnectGame:
    def __init__(self, board):
        self.board = board
        self.rows = len(board)
        self.cols = len(board[0])

    def get_winner(self):
        for row in range(self.rows):
            for col in range(self.cols):
                if self.board[row][col] != '.':
                    winner = self.board[row][col]
                    if self.check_connection(row, col, winner):
                        return winner
        return None

    def check_connection(self, row, col, player):
        visited = set()
        return self.dfs(row, col, player, visited)

    def dfs(self, row, col, player, visited):
        if (row, col) in visited:
            return False
        visited.add((row, col))
        if row == 0 and player == 'O':
            return True
        if col == self.cols - 1 and player == 'X':
            return True

        for dr, dc in [(1, 0), (0, 1), (-1, 1), (-1, 0), (0, -1), (1, -1)]:
            new_row = row + dr
            new_col = col + dc
            if 0 <= new_row < self.rows and 0 <= new_col < self.cols and self.board[new_row][new_col] == player:
                if self.dfs(new_row, new_col, player, visited):
                    return True
        return False