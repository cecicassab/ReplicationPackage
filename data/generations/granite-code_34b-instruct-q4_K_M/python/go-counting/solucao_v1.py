class Board:
    """Count territories of each player in a Go game

    Args:
        board (list[str]): A two-dimensional Go board
    """

    def __init__(self, board):
        self.board = board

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
        if not self.is_valid_coordinate(x, y):
            raise ValueError('Invalid coordinate')

        owner = self.board[y][x]
        territory = set()
        visited = set()

        def dfs(x, y):
            if (x, y) in visited:
                return
            visited.add((x, y))
            territory.add((x, y))
            for dx, dy in [(-1, 0), (1, 0), (0, -1), (0, 1)]:
                nx, ny = x + dx, y + dy
                if self.is_valid_coordinate(nx, ny) and self.board[ny][nx] == owner:
                    dfs(nx, ny)

        dfs(x, y)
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
        territories = {}
        for y in range(len(self.board)):
            for x in range(len(self.board[y])):
                owner, territory = self.territory(x, y)
                if owner not in territories:
                    territories[owner] = set()
                territories[owner].update(territory)
        return territories

    def is_valid_coordinate(self, x, y):
        return 0 <= x < len(self.board[0]) and 0 <= y < len(self.board)