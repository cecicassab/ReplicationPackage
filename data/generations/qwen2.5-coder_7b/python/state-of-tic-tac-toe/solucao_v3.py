def gamestate(board):
    # Check if the board is valid
    if len(board) != 3 or any(len(row) != 3 for row in board):
        raise ValueError("Invalid board: board must be 3x3")
    
    # Check if the board contains only 'X', 'O', and ' '
    if not all(cell in 'XO ' for row in board for cell in row):
        raise ValueError("Invalid board: board must contain only 'X', 'O', and ' '")
    
    # Count the number of 'X' and 'O' on the board
    count_X = sum(row.count('X') for row in board)
    count_O = sum(row.count('O') for row in board)
    
    # Check if the turn order is correct
    if count_X < count_O or count_X - count_O > 1:
        raise ValueError("Wrong turn order: X went twice")
    
    # Check if the game is won
    winning_combinations = [
        [(0, 0), (0, 1), (0, 2)], [(1, 0), (1, 1), (1, 2)], [(2, 0), (2, 1), (2, 2)],
        [(0, 0), (1, 0), (2, 0)], [(0, 1), (1, 1), (2, 1)], [(0, 2), (1, 2), (2, 2)],
        [(0, 0), (1, 1), (2, 2)], [(0, 2), (1, 1), (2, 0)]
    ]
    
    for combination in winning_combinations:
        if all(board[row][col] == 'X' for row, col in combination):
            if count_O > count_X:
                raise ValueError("Impossible board: game should have ended after the game was won")
            return "win"
        if all(board[row][col] == 'O' for row, col in combination):
            if count_X > count_O:
                raise ValueError("Impossible board: game should have ended after the game was won")
            return "win"
    
    # Check if the game is a draw
    if count_X + count_O == 9:
        return "draw"
    
    # If none of the above conditions are met, the game is ongoing
    return "ongoing"