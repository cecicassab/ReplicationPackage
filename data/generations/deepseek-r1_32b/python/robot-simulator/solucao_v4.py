EAST = 1
NORTH = 0
WEST = 3
SOUTH = 2

class Robot:
    directions = [(0, 1), (1, 0), (0, -1), (-1, 0)]
    
    def __init__(self, direction=NORTH, x_pos=0, y_pos=0):
        self.direction = direction
        self.x_pos = x_pos
        self.y_pos = y_pos
    
    def process(self, instructions):
        for move in instructions:
            if move == 'R':
                self.direction = (self.direction + 1) % 4
            elif move == 'L':
                self.direction = (self.direction - 1) % 4
            elif move == 'A':
                dx, dy = Robot.directions[self.direction]
                self.x_pos += dx
                self.y_pos += dy