# Global variables for directions
NORTH = 0
EAST = 1
SOUTH = 2
WEST = 3

class Robot:
    directions = {
        NORTH: (0, 1),
        EAST: (1, 0),
        SOUTH: (0, -1),
        WEST: (-1, 0)
    }

    def __init__(self, direction=NORTH, x_pos=0, y_pos=0):
        self.x_pos = x_pos
        self.y_pos = y_pos
        self.direction = direction

    def process_commands(self, commands):
        for cmd in commands:
            if cmd == 'R':
                self.direction = (self.direction + 1) % 4
            elif cmd == 'L':
                self.direction = (self.direction - 1) % 4
            elif cmd == 'A':
                dx, dy = Robot.directions[self.direction]
                self.x_pos += dx
                self.y_pos += dy