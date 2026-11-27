class ConnectGame:
    def __init__(self, board):
        self.board = board

    def get_winner(self):
        for i in range(len(self.board)):
            for j in range(len(self.board[i])):
                if self.board[i][j] == 'O':
                    if self.check_horizontal(i, j) or self.check_vertical(i, j):
                        return 'O'
                elif self.board[i][j] == 'X':
                    if self.check_horizontal(i, j) or self.check_vertical(i, j):
                        return 'X'
        return None

    def check_horizontal(self, i, j):
        count = 1
        while j + count < len(self.board[i]) and self.board[i][j + count] == self.board[i][j]:
            count += 1
        while j - count >= 0 and self.board[i][j - count] == self.board[i][j]:
            count += 1
        return count >= 4

    def check_vertical(self, i, j):
        count = 1
        while i + count < len(self.board) and self.board[i + count][j] == self.board[i][j]:
            count += 1
        while i - count >= 0 and self.board[i - count][j] == self.board[i][j]:
            count += 1
        return count >= 4