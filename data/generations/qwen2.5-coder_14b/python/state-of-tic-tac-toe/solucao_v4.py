class TicTacToe:
    def __init__(self, board):
        self.board = board
        self.size = len(board)
        self.winner = None
        self.check_board_validity()

    def check_board_validity(self):
        x_count = sum(row.count('X') for row in self.board)
        o_count = sum(row.count('O') for row in self.board)
        
        if o_count > x_count or x_count - o_count > 1:
            raise ValueError("Wrong turn order: O started")
        
        if self.check_win('X') and self.check_win('O'):
            raise ValueError("Impossible board: game should have ended after the game was won")
        
        if self.check_win('X') and x_count != o_count + 1:
            raise ValueError("Wrong turn order: X went twice")
        
        if self.check_win('O') and x_count != o_count:
            raise ValueError("Wrong turn order: O went twice")

    def check_win(self, player):
        for i in range(self.size):
            if all(self.board[i][j] == player for j in range(self.size)):  # Check rows
                return True
            if all(self.board[j][i] == player for j in range(self.size)):  # Check columns
                return True
        
        if all(self.board[i][i] == player for i in range(self.size)):  # Check main diagonal
            return True
        if all(self.board[i][self.size - 1 - i] == player for i in range(self.size)):  # Check anti-diagonal
            return True
        
        return False

    def get_game_state(self):
        if self.check_win('X'):
            return 'win'
        if self.check_win('O'):
            return 'win'
        if all(all(cell != ' ' for cell in row) for row in self.board):
            return 'draw'
        return 'ongoing'

def gamestate(board):
    ttt = TicTacToe(board)
    return ttt.get_game_state()