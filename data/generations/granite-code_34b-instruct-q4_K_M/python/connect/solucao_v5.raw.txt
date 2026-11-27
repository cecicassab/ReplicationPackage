class ConnectGame:
    def __init__(self, board):
        self.board = board

    def get_winner(self):
        winner = None
        for i in range(len(self.board)):
            for j in range(len(self.board[i])):
                if self.board[i][j] == 'O':
                    if i == 0 and self.board[i+1][j] == 'X':
                        winner = 'O'
                    elif i == len(self.board)-1 and self.board[i-1][j] == 'X':
                        winner = 'O'
                    elif j == 0 and self.board[i][j+1] == 'X':
                        winner = 'O'
                    elif j == len(self.board[i])-1 and self.board[i][j-1] == 'X':
                        winner = 'O'
                    elif self.board[i+1][j] == 'X' or self.board[i-1][j] == 'X' or self.board[i][j+1] == 'X' or self.board[i][j-1] == 'X':
                        winner = 'O'
        return winner