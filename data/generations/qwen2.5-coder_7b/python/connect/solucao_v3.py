class ConnectGame:
    def __init__(self, board):
        self.board = [list(row) for row in board.split('\n') if row]
        self.size = len(self.board)
        self.player1 = 'O'
        self.player2 = 'X'
        self.directions = [(-1, 0), (-1, 1), (0, 1), (1, 1), (1, 0), (1, -1)]

    def get_winner(self):
        if self.check_winner(self.player1):
            return self.player1
        elif self.check_winner(self.player2):
            return self.player2
        else:
            return None

    def check_winner(self, player):
        if player == self.player1:
            start_points = [(i, 0) for i in range(self.size)]
        else:
            start_points = [(0, i) for i in range(self.size)]

        visited = [[False for _ in range(self.size)] for _ in range(self.size)]

        def dfs(x, y):
            if x < 0 or x >= self.size or y < 0 or y >= self.size or visited[x][y] or self.board[x][y] != player:
                return False
            if player == self.player1 and x == self.size - 1 or player == self.player2 and y == self.size - 1:
                return True
            visited[x][y] = True
            for dx, dy in self.directions:
                if dfs(x + dx, y + dy):
                    return True
            return False

        for x, y in start_points:
            if dfs(x, y):
                return True
        return False