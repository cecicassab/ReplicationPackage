def gamestate(board):
    # Check if the board is valid
    if not all(len(row) == 3 for row in board) or len(board) != 3:
        raise ValueError("Invalid board: board must be a 3x3 grid")
    
    # Count the number of Xs and Os
    x_count = sum(row.count('X') for row in board)
    o_count = sum(row.count('O') for row in board)
    
    # Check if the turn order is correct
    if x_count < o_count or x_count - o_count > 1:
        raise ValueError("Wrong turn order: X went twice")
    
    # Check if the game has ended
    if x_count + o_count == 9:
        raise ValueError("Impossible board: game should have ended after the game was won")
    
    # Check for a win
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
    
    if any(combination == ['X', 'X', 'X'] for combination in winning_combinations):
        return "win"
    if any(combination == ['O', 'O', 'O'] for combination in winning_combinations):
        return "win"
    
    # Check if the game is ongoing
    if x_count + o_count < 9:
        return "ongoing"
    
    # If none of the above, it's a draw
    return "draw"