class Board:
    """Count territories of each player in a Go game

    Args:
        board (list[str]): A two-dimensional Go board
    """

    def __init__(self, board):
        self.board = board
        self.rows = len(board)
        self.cols = len(board[0])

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
        if x < 0 or x >= self.cols or y < 0 or y >= self.rows:
            raise ValueError('Invalid coordinate')
        if self.board[y][x] != '.':
            return self.board[y][x], {(x, y)}
        
        visited = set()
        territory = set()
        def dfs(x, y):
            if (x, y) in visited or x < 0 or x >= self.cols or y < 0 or y >= self.rows:
                return
            visited.add((x, y))
            if self.board[y][x] == '.':
                territory.add((x, y))
                dfs(x + 1, y)
                dfs(x - 1, y)
                dfs(x, y + 1)
                dfs(x, y - 1)
            elif self.board[y][x] == 'W' or self.board[y][x] == 'B':
                return self.board[y][x]
            
        owner = dfs(x, y)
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
        territories = {'W': set(), 'B': set(), '': set()}
        for y in range(self.rows):
            for x in range(self.cols):
                owner, territory = self.territory(x, y)
                territories[owner].update(territory)
        return territories