class TicTacToe:
    def __init__(self, board):
        self.board = board
        self.validate_board()
        self.winning_lines = [
            [0, 1, 2], [3, 4, 5], [6, 7, 8],  # rows
            [0, 3, 6], [1, 4, 7], [2, 5, 8],  # columns
            [0, 4, 8], [2, 4, 6]              # diagonals
        ]

    def validate_board(self):
        x_count = self.board.count('X')
        o_count = self.board.count('O')
        if o_count > x_count or x_count - o_count > 1:
            raise ValueError("Wrong turn order")
        if self.has_winner('X') and self.has_winner('O'):
            raise ValueError("Impossible board: game should have ended after the game was won")
        if self.has_winner('X') and x_count != o_count + 1:
            raise ValueError("Wrong turn order: X went twice")
        if self.has_winner('O') and o_count != x_count:
            raise ValueError("Wrong turn order: O went twice")

    def has_winner(self, player):
        for line in self.winning_lines:
            if all(self.board[i] == player for i in line):
                return True
        return False

    def is_draw(self):
        return ' ' not in self.board and not self.has_winner('X') and not self.has_winner('O')

    def is_ongoing(self):
        return not self.is_draw() and not self.has_winner('X') and not self.has_winner('O')

def gamestate(board):
    game = TicTacToe(board)
    if game.is_ongoing():
        return "ongoing"
    elif game.is_draw():
        return "draw"
    elif game.has_winner('X'):
        return "win"
    elif game.has_winner('O'):
        return "win"