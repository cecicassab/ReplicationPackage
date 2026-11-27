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
        owner = self.flood_fill(x, y, visited)
        return owner, visited

    def territories(self):
        """Find the owners and the territories of the whole board

        Args:
            none

        Returns:
            dict(str, set): A dictionary whose key being the owner
                        , i.e. "W", "B", "".  The value being a set
                        of coordinates owned by the owner.
        """
        territory_map = {'W': set(), 'B': set(), '': set()}
        for y in range(self.rows):
            for x in range(self.cols):
                if self.board[y][x] == '.':
                    owner, territory = self.territory(x, y)
                    territory_map[owner].update(territory)
        return territory_map

    def flood_fill(self, x, y, visited):
        """Recursively explore connected empty spaces."""
        if (x, y) in visited or x < 0 or x >= self.cols or y < 0 or y >= self.rows:
            return ''
        visited.add((x, y))
        if self.board[y][x] != '.':
            return self.board[y][x]
        # Explore neighbors
        owner = ''
        owner = self.flood_fill(x + 1, y, visited)
        if owner == '':
            owner = self.flood_fill(x - 1, y, visited)
        if owner == '':
            owner = self.flood_fill(x, y + 1, visited)
        if owner == '':
            owner = self.flood_fill(x, y - 1, visited)
        return owner