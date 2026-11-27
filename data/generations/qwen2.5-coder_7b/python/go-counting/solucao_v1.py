class Board:
    """Count territories of each player in a Go game

    Args:
        board (list[str]): A two-dimensional Go board
    """

    def __init__(self, board):
        self.board = board
        self.rows = len(board)
        self.cols = len(board[0])
        self.owner = None
        self.territories = set()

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

        if self.board[y][x] != '.':
            return '', set()

        self.owner = ''
        self.territories = set()
        self._explore(x, y)
        return self.owner, self.territories

    def territories(self):
        """Find the owners and the territories of the whole board

        Args:
            none

        Returns:
            dict(str, set): A dictionary whose key being the owner
                        , i.e. "W", "B", "".  The value being a set
                        of coordinates owned by the owner.
        """
        visited = set()
        result = {'W': set(), 'B': set(), '': set()}

        for y in range(self.rows):
            for x in range(self.cols):
                if (x, y) not in visited and self.board[y][x] == '.':
                    self.owner = ''
                    self.territories = set()
                    self._explore(x, y)
                    result[self.owner].update(self.territories)
                    visited.update(self.territories)

        return result

    def _explore(self, x, y):
        if (x, y) in self.territories:
            return

        self.territories.add((x, y))

        for dx, dy in [(-1, 0), (1, 0), (0, -1), (0, 1)]:
            nx, ny = x + dx, y + dy
            if 0 <= nx < self.cols and 0 <= ny < self.rows:
                if self.board[ny][nx] == '.':
                    self._explore(nx, ny)
                elif self.board[ny][nx] == self.owner:
                    continue
                else:
                    self.owner = ''
                    return
            else:
                self.owner = ''
                return