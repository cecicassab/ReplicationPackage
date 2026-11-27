class ConnectGame:
    def __init__(self, board):
        self.board = board

    def get_winner(self):
        winner = None
        for i in range(len(self.board)):
            for j in range(len(self.board[i])):
                if self.board[i][j] == 'O':
                    if self.check_winner(i, j, 'O'):
                        winner = 'O'
                        return winner
                elif self.board[i][j] == 'X':
                    if self.check_winner(i, j, 'X'):
                        winner = 'X'
                        return winner
        return winner

    def check_winner(self, i, j, player):
        if self.check_horizontal(i, j, player) or self.check_vertical(i, j, player) or self.check_diagonal(i, j, player):
            return True
        return False

    def check_horizontal(self, i, j, player):
        if j > 0 and self.board[i][j-1] == player:
            return True
        if j < len(self.board[i])-1 and self.board[i][j+1] == player:
            return True
        return False

    def check_vertical(self, i, j, player):
        if i > 0 and self.board[i-1][j] == player:
            return True
        if i < len(self.board)-1 and self.board[i+1][j] == player:
            return True
        return False

    def check_diagonal(self, i, j, player):
        if i > 0 and j > 0 and self.board[i-1][j-1] == player:
            return True
        if i < len(self.board)-1 and j < len(self.board[i])-1 and self.board[i+1][j+1] == player:
            return True
        if i > 0 and j < len(self.board[i])-1 and self.board[i-1][j+1] == player:
            return True
        if i < len(self.board)-1 and j > 0 and self.board[i+1][j-1] == player:
            return True
        return False