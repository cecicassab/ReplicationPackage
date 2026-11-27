def gamestate(board):
    def count_marks(board, mark):
        return sum(row.count(mark) for row in board)

    def check_winner(board, mark):
        # Check rows, columns, and diagonals for a win
        for i in range(3):
            if all(board[i][j] == mark for j in range(3)) or all(board[j][i] == mark for j in range(3)):
                return True
        if all(board[i][i] == mark for i in range(3)) or all(board[i][2 - i] == mark for i in range(3)):
            return True
        return False

    x_count = count_marks(board, 'X')
    o_count = count_marks(board, 'O')

    if o_count > x_count or x_count > o_count + 1:
        raise ValueError("Wrong turn order: invalid number of marks")

    if check_winner(board, 'X') and check_winner(board, 'O'):
        raise ValueError("Impossible board: game should have ended after the game was won")

    if check_winner(board, 'X'):
        if x_count != o_count + 1:
            raise ValueError("Wrong turn order: X went twice")
        return "win"

    if check_winner(board, 'O'):
        if x_count != o_count:
            raise ValueError("Wrong turn order: O went twice")
        return "win"

    if x_count + o_count == 9:
        return "draw"

    return "ongoing"