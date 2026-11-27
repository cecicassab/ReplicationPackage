def tick(matrix):
    """
    Apply the rules to each cell, and return the next generation.
    """
    next_gen = [[0 for x in range(len(matrix[0]))] for y in range(len(matrix))]
    for i in range(len(matrix)):
        for j in range(len(matrix[0])):
            live_neighbors = 0
            for x in range(i-1, i+2):
                for y in range(j-1, j+2):
                    if x == i and y == j:
                        continue
                    if x < 0 or y < 0 or x >= len(matrix) or y >= len(matrix[0]):
                        continue
                    live_neighbors += matrix[x][y]
            if matrix[i][j] == 1 and (live_neighbors == 2 or live_neighbors == 3):
                next_gen[i][j] = 1
            elif matrix[i][j] == 0 and live_neighbors == 3:
                next_gen[i][j] = 1
    return next_gen