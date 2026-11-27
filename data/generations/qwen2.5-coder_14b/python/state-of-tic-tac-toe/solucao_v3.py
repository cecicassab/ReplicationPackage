class TicTacToe:
    def __init__(self, board):
        self.board = board
        self.size = len(board)
        self.winning_lines = self._generate_winning_lines()

    def _generate_winning_lines(self):
        lines = []
        # Rows
        for row in self.board:
            lines.append(row)
        # Columns
        for col in range(self.size):
            lines.append([self.board[row][col] for row in range(self.size)])
        # Diagonals
        lines.append([self.board[i][i] for i in range(self.size)])
        lines.append([self.board[i][self.size - 1 - i] for i in range(self.size)])
        return lines

    def check_winner(self):
        for line in self.winning_lines:
            if line.count('X') == self.size:
                return 'X'
            if line.count('O') == self.size:
                return 'O'
        return None

    def check_turn_order(self):
        x_count = sum(row.count('X') for row in self.board)
        o_count = sum(row.count('O') for row in self.board)
        if o_count > x_count:
            raise ValueError("Wrong turn order: O started")
        if x_count - o_count > 1:
            raise ValueError("Wrong turn order: X went twice")

    def check_game_end(self):
        if self.check_winner():
            if sum(row.count('') for row in self.board) > 0:
                raise ValueError("Impossible board: game should have ended after the game was won")
        elif sum(row.count('') for row in self.board) == 0:
            return 'Draw'
        return 'Ongoing'

def gamestate(board):
    ttt = TicTacToe(board)
    ttt.check_turn_order()
    return ttt.check_game_end()