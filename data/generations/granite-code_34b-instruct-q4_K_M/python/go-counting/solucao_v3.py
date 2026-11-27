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
        if x < 0 or x >= len(self.board[0]) or y < 0 or y >= len(self.board):
            raise ValueError("Invalid coordinate")

        if self.board[y][x] == "I":
            raise ValueError("Invalid coordinate")

        owner = self.board[y][x]
        territory = set()

        def dfs(x, y):
            if x < 0 or x >= len(self.board[0]) or y < 0 or y >= len(self.board):
                return
            if self.board[y][x] == owner or self.board[y][x] == "I":
                if (x, y) not in territory:
                    territory.add((x, y))
                    dfs(x + 1, y)
                    dfs(x - 1, y)
                    dfs(x, y + 1)
                    dfs(x, y - 1)

        dfs(x, y)
        return (owner, territory)

    def territories(self):
        """Find the owners and the territories of the whole board

        Args:
            none

        Returns:
            dict(str, set): A dictionary whose key being the owner
                        , i.e. "W", "B", "".  The value being a set
                        of coordinates owned by the owner.
        """
        territories = {"W": set(), "B": set(), "": set()}

        for y in range(len(self.board)):
            for x in range(len(self.board[0])):
                if self.board[y][x] == "I":
                    continue
                owner, territory = self.territory(x, y)
                territories[owner].update(territory)

        return territories