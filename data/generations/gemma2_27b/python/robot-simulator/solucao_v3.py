EAST = (1, 0)
NORTH = (0, 1)
WEST = (-1, 0)
SOUTH = (0, -1)


class Robot:
    def __init__(self, direction=NORTH, x_pos=0, y_pos=0):
        self.direction = direction
        self.x_pos = x_pos
        self.y_pos = y_pos

    def turn_right(self):
        if self.direction == EAST:
            self.direction = SOUTH
        elif self.direction == SOUTH:
            self.direction = WEST
        elif self.direction == WEST:
            self.direction = NORTH
        else:
            self.direction = EAST

    def turn_left(self):
        if self.direction == EAST:
            self.direction = NORTH
        elif self.direction == SOUTH:
            self.direction = EAST
        elif self.direction == WEST:
            self.direction = SOUTH
        else:
            self.direction = WEST

    def advance(self):
        self.x_pos += self.direction[0]
        self.y_pos += self.direction[1]

    def simulate(self, instructions):
        for instruction in instructions:
            if instruction == 'R':
                self.turn_right()
            elif instruction == 'L':
                self.turn_left()
            elif instruction == 'A':
                self.advance()