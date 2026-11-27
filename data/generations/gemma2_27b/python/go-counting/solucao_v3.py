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
        queue = [(x, y)]
        territory = set()
        while queue:
            cx, cy = queue.pop(0)
            if (cx, cy) in visited:
                continue
            visited.add((cx, cy))
            if self.board[cy][cx] != '.':
                return self.board[cy][cx], territory
            territory.add((cx, cy))
            for nx, ny in [(cx + 1, cy), (cx - 1, cy), (cx, cy + 1), (cx, cy - 1)]:
                if 0 <= nx < self.cols and 0 <= ny < self.rows and self.board[ny][nx] == '.':
                    queue.append((nx, ny))
        return '', territory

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