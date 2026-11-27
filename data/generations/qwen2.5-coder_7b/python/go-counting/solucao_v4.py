class Board:
    """Count territories of each player in a Go game

    Args:
        board (list[str]): A two-dimensional Go board
    """

    def __init__(self, board):
        self.board = board
        self.rows = len(board)
        self.cols = len(board[0])
        self.visited = [[False] * self.cols for _ in range(self.rows)]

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
        if not (0 <= x < self.cols and 0 <= y < self.rows):
            raise ValueError('Invalid coordinate')

        if self.visited[y][x]:
            return '', set()

        owner = self.board[y][x]
        if owner == '.':
            return '', set()

        territory = set()
        self._dfs(x, y, owner, territory)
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
        for y in range(self.rows):
            for x in range(self.cols):
                if not self.visited[y][x]:
                    owner, territory = self.territory(x, y)
                    result[owner].update(territory)
        return result

    def _dfs(self, x, y, owner, territory):
        if not (0 <= x < self.cols and 0 <= y < self.rows):
            return

        if self.visited[y][x]:
            return

        if self.board[y][x] != owner and self.board[y][x] != '.':
            return

        self.visited[y][x] = True
        territory.add((x, y))

        self._dfs(x + 1, y, owner, territory)
        self._dfs(x - 1, y, owner, territory)
        self._dfs(x, y + 1, owner, territory)
        self._dfs(x, y - 1, owner, territory)