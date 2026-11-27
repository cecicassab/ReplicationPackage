class ConnectGame:
    def __init__(self, board):
        self.board = board
        self.rows = len(board)
        self.cols = len(board[0])

    def get_winner(self):
        for row in range(self.rows):
            for col in range(self.cols):
                if self.board[row][col] != '.':
                    winner = self.board[row][col]
                    if self.check_connection(row, col, winner):
                        return winner
        return None

    def check_connection(self, row, col, player):
        # Check horizontal connection
        if col == 0 or col == self.cols - 1:
            return True

        # Check vertical connection
        if row == 0 or row == self.rows - 1:
            return True

        # Check diagonal connections
        return self.check_diagonal(row, col, player, 1, 0) or \
               self.check_diagonal(row, col, player, 0, 1) or \
               self.check_diagonal(row, col, player, -1, 1) or \
               self.check_diagonal(row, col, player, 1, -1)

    def check_diagonal(self, row, col, player, row_offset, col_offset):
        while 0 <= row < self.rows and 0 <= col < self.cols:
            if self.board[row][col] != player:
                return False
            row += row_offset
            col += col_offset
        return True