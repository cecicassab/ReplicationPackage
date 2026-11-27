def gamestate(board):
    def count_marks(board, mark):
        return sum(row.count(mark) for row in board)

    def check_winner(board, mark):
        winning_combinations = [
            [board[0][0], board[0][1], board[0][2]],
            [board[1][0], board[1][1], board[1][2]],
            [board[2][0], board[2][1], board[2][2]],
            [board[0][0], board[1][0], board[2][0]],
            [board[0][1], board[1][1], board[2][1]],
            [board[0][2], board[1][2], board[2][2]],
            [board[0][0], board[1][1], board[2][2]],
            [board[0][2], board[1][1], board[2][0]],
        ]
        return any(all(cell == mark for cell in combo) for combo in winning_combinations)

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