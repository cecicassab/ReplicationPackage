def gamestate(board):
    def count_marks():
        x_count = sum(row.count('X') for row in board)
        o_count = sum(row.count('O') for row in board)
        return x_count, o_count

    def check_winner(mark):
        # Check rows, columns, and diagonals
        for i in range(3):
            if all(board[i][j] == mark for j in range(3)) or all(board[j][i] == mark for j in range(3)):
                return True
        if all(board[i][i] == mark for i in range(3)) or all(board[i][2 - i] == mark for i in range(3)):
            return True
        return False

    x_count, o_count = count_marks()

    if o_count > x_count or x_count > o_count + 1:
        raise ValueError("Wrong turn order: invalid number of marks")

    if check_winner('X') and check_winner('O'):
        raise ValueError("Impossible board: game should have ended after the game was won")

    if check_winner('X'):
        if o_count >= x_count:
            raise ValueError("Impossible board: X won but O played more turns")
        return "win"

    if check_winner('O'):
        if x_count > o_count:
            raise ValueError("Impossible board: O won but X played more turns")
        return "win"

    if x_count + o_count == 9:
        return "draw"

    return "ongoing"