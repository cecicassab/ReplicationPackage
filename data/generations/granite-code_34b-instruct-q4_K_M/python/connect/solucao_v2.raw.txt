class ConnectGame:
    def __init__(self, board):
        self.board = board

    def get_winner(self):
        for i in range(len(self.board)):
            for j in range(len(self.board[i])):
                if self.board[i][j] == 'X':
                    if self.check_horizontal(i, j) or self.check_vertical(i, j):
                        return 'X'
                elif self.board[i][j] == 'O':
                    if self.check_horizontal(i, j) or self.check_vertical(i, j):
                        return 'O'
        return None

    def check_horizontal(self, i, j):
        count = 1
        for k in range(j+1, len(self.board[i])):
            if self.board[i][k] == self.board[i][j]:
                count += 1
            else:
                break
        for k in range(j-1, -1, -1):
            if self.board[i][k] == self.board[i][j]:
                count += 1
            else:
                break
        return count >= 4

    def check_vertical(self, i, j):
        count = 1
        for k in range(i+1, len(self.board)):
            if self.board[k][j] == self.board[i][j]:
                count += 1
            else:
                break
        for k in range(i-1, -1, -1):
            if self.board[k][j] == self.board[i][j]:
                count += 1
            else:
                break
        return count >= 4