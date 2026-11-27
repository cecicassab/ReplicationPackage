def gamestate(board):
    def check_win(player):
        for i in range(3):
            if board[i * 3] == board[i * 3 + 1] == board[i * 3 + 2] == player:
                return True
        for i in range(3):
            if board[i] == board[i + 3] == board[i + 6] == player:
                return True
        if board[0] == board[4] == board[8] == player:
            return True
        if board[2] == board[4] == board[6] == player:
            return True
        return False

    def check_draw():
        for i in range(9):
            if board[i] == 0:
                return False
        return True

    if board[0] == 1 and board[1] == 1:
        raise ValueError("Wrong turn order: O started")
    if board[0] == 1 and board[0] == board[1]:
        raise ValueError("Wrong turn order: X went twice")
    if check_win(1) and check_win(2):
        raise ValueError("Impossible board: game should have ended after the game was won")
    if check_win(1):
        return "X won"
    if check_win(2):
        return "O won"
    if check_draw():
        return "draw"
    return "ongoing"