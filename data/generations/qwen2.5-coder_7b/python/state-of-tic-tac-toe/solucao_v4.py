def gamestate(board):
    # Check if the board is valid
    if not all(len(row) == 3 for row in board) or len(board) != 3:
        raise ValueError("Invalid board: board must be a 3x3 grid")
    
    # Count the number of X and O on the board
    count_x = sum(row.count('X') for row in board)
    count_o = sum(row.count('O') for row in board)
    
    # Check if the turn order is correct
    if count_x < count_o or count_x - count_o > 1:
        raise ValueError("Wrong turn order: invalid number of X and O")
    
    # Check if the game has ended
    if count_x + count_o == 9:
        return "Draw"
    
    # Check for a win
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
            return "X wins"
        if all(board[row][col] == 'O' for row, col in combination):
            return "O wins"
    
    # If no win and not a draw, the game is ongoing
    return "Ongoing"