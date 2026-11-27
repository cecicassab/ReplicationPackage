def gamestate(board):
    # Check if the board is valid
    if len(board) != 3 or any(len(row) != 3 for row in board):
        raise ValueError("Invalid board: board must be 3x3")
    
    # Count the number of X and O on the board
    x_count = sum(row.count('X') for row in board)
    o_count = sum(row.count('O') for row in board)
    
    # Check if the turn order is correct
    if x_count < o_count or x_count - o_count > 1:
        raise ValueError("Wrong turn order")
    
    # Check if the game has ended
    if x_count + o_count == 9:
        raise ValueError("Game is a draw")
    
    # Check if there is a winner
    winning_combinations = [
        [board[0][0], board[0][1], board[0][2]],
        [board[1][0], board[1][1], board[1][2]],
        [board[2][0], board[2][1], board[2][2]],
        [board[0][0], board[1][0], board[2][0]],
        [board[0][1], board[1][1], board[2][1]],
        [board[0][2], board[1][2], board[2][2]],
        [board[0][0], board[1][1], board[2][2]],
        [board[0][2], board[1][1], board[2][0]]
    ]
    
    if any(combination.count('X') == 3 for combination in winning_combinations):
        return "X wins"
    elif any(combination.count('O') == 3 for combination in winning_combinations):
        return "O wins"
    
    return "Ongoing"