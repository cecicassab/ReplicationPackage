def tick(matrix):
    """Applies the rules to each cell and returns the next generation."""
    next_gen = [[0] * len(row) for row in matrix]
    for i in range(len(matrix)):
        for j in range(len(matrix[0])):
            live_neighbors = count_live_neighbors(matrix, i, j)
            if matrix[i][j] == 1 and (live_neighbors == 2 or live_neighbors == 3):
                next_gen[i][j] = 1
            elif matrix[i][j] == 0 and live_neighbors == 3:
                next_gen[i][j] = 1
    return next_gen

def count_live_neighbors(matrix, i, j):
    """Counts the number of live neighbors for a given cell."""
    neighbors = 0
    for x in range(i-1, i+2):
        for y in range(j-1, j+2):
            if x == i and y == j:
                continue
            if 0 <= x < len(matrix) and 0 <= y < len(matrix[0]):
                if matrix[x][y] == 1:
                    neighbors += 1
    return neighbors