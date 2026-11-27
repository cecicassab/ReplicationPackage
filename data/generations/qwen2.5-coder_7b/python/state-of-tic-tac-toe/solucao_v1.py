def gamestate(board):
    # Check if the board is valid
    if len(board) != 3 or any(len(row) != 3 for row in board):
        raise ValueError("Invalid board: board must be 3x3")
    
    # Count the number of Xs and Os
    count_x = sum(row.count('X') for row in board)
    count_o = sum(row.count('O') for row in board)
    
    # Check if the turn order is correct
    if count_x < count_o or count_x > count_o + 1:
        raise ValueError("Wrong turn order: X went twice")
    
    # Check if the game is won
    winning_combinations = [
        [(0, 0), (0, 1), (0, 2)],
        [(1, 0), (1, 1), (1, 2)],
        [(2, 0), (2, 1), (2, 2)],
        [(0, 0), (1, 0), (2, 0)],
        [(0, 1), (1, 1), (2, 1)],
        [(0, 2), (1, 2), (2, 2)],
        [(0, 0), (1, 1), (2, 2)],
        [(0, 2), (1, 1), (2, 0)]
    ]
    
    for combination in winning_combinations:
        if all(board[row][col] == 'X' for row, col in combination):
            if count_x != count_o + 1:
                raise ValueError("Impossible board: game should have ended after the game was won")
            return "win"
        if all(board[row][col] == 'O' for row, col in combination):
            if count_x != count_o:
                raise ValueError("Impossible board: game should have ended after the game was won")
            return "win"
    
    # Check if the game is a draw
    if count_x + count_o == 9:
        return "draw"
    
    # If none of the above conditions are met, the game is ongoing
    return "ongoing"