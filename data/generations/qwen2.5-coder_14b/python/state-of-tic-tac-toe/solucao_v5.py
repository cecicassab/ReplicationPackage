class TicTacToe:
    def __init__(self, board):
        self.board = board
        self.validate_board()
        self.winning_lines = [
            [0, 1, 2], [3, 4, 5], [6, 7, 8],  # Rows
            [0, 3, 6], [1, 4, 7], [2, 5, 8],  # Columns
            [0, 4, 8], [2, 4, 6]              # Diagonals
        ]

    def validate_board(self):
        x_count = sum(row.count('X') for row in self.board)
        o_count = sum(row.count('O') for row in self.board)
        
        if o_count > x_count or x_count - o_count > 1:
            raise ValueError("Wrong turn order: O started")
        
        if self.has_winner('X') and self.has_winner('O'):
            raise ValueError("Impossible board: game should have ended after the game was won")
        
        if self.has_winner('X') and x_count != o_count + 1:
            raise ValueError("Wrong turn order: X went twice")
        
        if self.has_winner('O') and x_count != o_count:
            raise ValueError("Wrong turn order: O went twice")

    def has_winner(self, player):
        for line in self.winning_lines:
            if all(self.board[i // 3][i % 3] == player for i in line):
                return True
        return False

    def is_draw(self):
        return all(cell in ['X', 'O'] for row in self.board for cell in row)

    def get_state(self):
        if self.has_winner('X'):
            return 'win'
        elif self.has_winner('O'):
            return 'win'
        elif self.is_draw():
            return 'draw'
        else:
            return 'ongoing'

def gamestate(board):
    ttt = TicTacToe(board)
    return ttt.get_state()