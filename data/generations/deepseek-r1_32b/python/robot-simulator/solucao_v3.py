EAST = 1
NORTH = 0
WEST = 3
SOUTH = 2

class Robot:
    direction_to_delta = [
        (0, 1),   # NORTH
        (1, 0),   # EAST
        (0, -1),  # SOUTH
        (-1, 0)   # WEST
    ]

    def __init__(self, direction=NORTH, x_pos=0, y_pos=0):
        self.direction = direction
        self.x = x_pos
        self.y = y_pos

    def process(self, commands):
        for cmd in commands:
            if cmd == 'R':
                self.direction = (self.direction + 1) % 4
            elif cmd == 'L':
                self.direction = (self.direction - 1) % 4
            elif cmd == 'A':
                dx, dy = self.direction_to_delta[self.direction]
                self.x += dx
                self.y += dy