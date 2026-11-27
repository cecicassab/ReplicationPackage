class ConnectGame:
    def __init__(self, board):
        self.board = board

    def get_winner(self):
        winner = None
        for i in range(len(self.board)):
            for j in range(len(self.board[i])):
                if self.board[i][j] == 'X':
                    if self.check_horizontal(i, j) or self.check_vertical(i, j):
                        winner = 'X'
                elif self.board[i][j] == 'O':
                    if self.check_horizontal(i, j) or self.check_vertical(i, j):
                        winner = 'O'
        return winner

    def check_horizontal(self, row, col):
        count = 1
        for j in range(col+1, len(self.board[row])):
            if self.board[row][j] == self.board[row][col]:
                count += 1
            else:
                break
        for j in range(col-1, -1, -1):
            if self.board[row][j] == self.board[row][col]:
                count += 1
            else:
                break
        return count >= 4

    def check_vertical(self, row, col):
        count = 1
        for i in range(row+1, len(self.board)):
            if self.board[i][col] == self.board[row][col]:
                count += 1
            else:
                break
        for i in range(row-1, -1, -1):
            if self.board[i][col] == self.board[row][col]:
                count += 1
            else:
                break
        return count >= 4