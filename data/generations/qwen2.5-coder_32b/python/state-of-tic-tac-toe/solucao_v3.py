def gamestate(board):
    def count_marks(board, mark):
        return sum(row.count(mark) for row in board)

    def check_winner(board, mark):
        lines = board + [list(col) for col in zip(*board)] + [[board[i][i] for i in range(3)], [board[i][2 - i] for i in range(3)]]
        return any(all(cell == mark for cell in line) for line in lines)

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