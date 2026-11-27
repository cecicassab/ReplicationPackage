def gamestate(board):
    def check_win(player):
        for i in range(3):
            if board[i][0] == board[i][1] == board[i][2] == player:
                return True
            if board[0][i] == board[1][i] == board[2][i] == player:
                return True
        if board[0][0] == board[1][1] == board[2][2] == player:
            return True
        if board[0][2] == board[1][1] == board[2][0] == player:
            return True
        return False

    def check_draw():
        for row in board:
            for cell in row:
                if cell == ' ':
                    return False
        return True

    x_count = 0
    o_count = 0
    for row in board:
        for cell in row:
            if cell == 'X':
                x_count += 1
            elif cell == 'O':
                o_count += 1

    if abs(x_count - o_count) > 1:
        raise ValueError("Wrong turn order: Invalid number of X and O")

    if check_win('X'):
        if check_win('O'):
            raise ValueError("Impossible board: game should have ended after the game was won")
        return 'win'
    elif check_win('O'):
        return 'win'
    elif check_draw():
        return 'draw'
    else:
        return 'ongoing'