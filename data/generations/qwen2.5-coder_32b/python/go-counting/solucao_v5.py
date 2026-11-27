class Board:
    """Count territories of each player in a Go game

    Args:
        board (list[str]): A two-dimensional Go board
    """

    def __init__(self, board):
        self.board = board
        self.rows = len(board)
        self.cols = len(board[0]) if self.rows > 0 else 0

    def territory(self, x, y):
        """Find the owner and the territories given a coordinate on
           the board

        Args:
            x (int): Column on the board
            y (int): Row on the board

        Returns:
            (str, set): A tuple, the first element being the owner
                        of that area.  One of "W", "B", "".  The
                        second being a set of coordinates, representing
                        the owner's territories.
        """
        if not (0 <= y < self.rows and 0 <= x < self.cols):
            raise ValueError('Invalid coordinate')
        
        if self.board[y][x] != ' ':
            return '', set()
        
        territory = set()
        visited = set()
        stack = [(x, y)]
        
        owner = None
        
        while stack:
            cx, cy = stack.pop()
            if (cx, cy) in visited:
                continue
            visited.add((cx, cy))
            territory.add((cx, cy))
            
            for nx, ny in [(cx + 1, cy), (cx - 1, cy), (cx, cy + 1), (cx, cy - 1)]:
                if not (0 <= ny < self.rows and 0 <= nx < self.cols):
                    continue
                if self.board[ny][nx] == ' ' and (nx, ny) not in visited:
                    stack.append((nx, ny))
                elif self.board[ny][nx] in 'WB':
                    if owner is None:
                        owner = self.board[ny][nx]
                    elif owner != self.board[ny][nx]:
                        return '', set()
        
        return owner, territory

    def territories(self):
        """Find the owners and the territories of the whole board

        Args:
            none

        Returns:
            dict(str, set): A dictionary whose key being the owner
                        , i.e. "W", "B", "".  The value being a set
                        of coordinates owned by the owner.
        """
        result = {'W': set(), 'B': set(), '': set()}
        visited = set()
        
        for y in range(self.rows):
            for x in range(self.cols):
                if (x, y) not in visited and self.board[y][x] == ' ':
                    owner, territory = self.territory(x, y)
                    result[owner].update(territory)
                    visited.update(territory)
        
        return result