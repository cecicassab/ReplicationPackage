class Queen:
    def __init__(self, row, column):
        if row < 0:
            raise ValueError("row not positive")
        if row >= 8:
            raise ValueError("row not on board")
        if column < 0:
            raise ValueError("column not positive")
        if column >= 8:
            raise ValueError("column not on board")
        
        self.row = row
        self.column = column

    def can_attack(self, another_queen):
        if self.row == another_queen.row and self.column == another_queen.column:
            raise ValueError("Invalid queen position: both queens in the same square")
        
        # Check if they are in the same row
        if self.row == another_queen.row:
            return True
        
        # Check if they are in the same column
        if self.column == another_queen.column:
            return True
        
        # Check if they are in the same diagonal
        if abs(self.row - another_queen.row) == abs(self.column - another_queen.column):
            return True
        
        return False