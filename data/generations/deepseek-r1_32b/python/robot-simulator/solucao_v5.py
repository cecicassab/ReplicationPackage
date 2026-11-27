EAST = 1
NORTH = 0
SOUTH = 2
WEST = 3


class Robot:
    def __init__(self, direction=NORTH, x_pos=0, y_pos=0):
        self.direction = direction
        self.x_pos = x_pos
        self.y_pos = y_pos

    def process(self, instructions):
        for cmd in instructions:
            if cmd == 'R':
                self.direction = (self.direction + 1) % 4
            elif cmd == 'L':
                self.direction = (self.direction - 1) % 4
            elif cmd == 'A':
                if self.direction == NORTH:
                    self.y_pos += 1
                elif self.direction == EAST:
                    self.x_pos += 1
                elif self.direction == SOUTH:
                    self.y_pos -= 1
                elif self.direction == WEST:
                    self.x_pos -= 1