def tick(matrix):
    """
    Given a matrix of 1s and 0s (corresponding to live and dead cells), apply the rules to each cell, and return the next generation.
    """
    next_gen = [[0 for _ in range(len(matrix[0]))] for _ in range(len(matrix))]
    for i in range(len(matrix)):
        for j in range(len(matrix[0])):
            live_neighbors = 0
            for x in range(i-1, i+2):
                for y in range(j-1, j+2):
                    if x == i and y == j:
                        continue
                    if 0 <= x < len(matrix) and 0 <= y < len(matrix[0]):
                        live_neighbors += matrix[x][y]
            if matrix[i][j] == 1 and (live_neighbors == 2 or live_neighbors == 3):
                next_gen[i][j] = 1
            elif matrix[i][j] == 0 and live_neighbors == 3:
                next_gen[i][j] = 1
    return next_gen