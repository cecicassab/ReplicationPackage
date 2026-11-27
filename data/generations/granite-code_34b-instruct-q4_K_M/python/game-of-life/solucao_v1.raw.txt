def tick(matrix):
    n = len(matrix)
    m = len(matrix[0])
    next_gen = [[0 for _ in range(m)] for _ in range(n)]
    for i in range(n):
        for j in range(m):
            live_neighbors = 0
            for x in range(i-1, i+2):
                for y in range(j-1, j+2):
                    if x == i and y == j:
                        continue
                    if 0 <= x < n and 0 <= y < m:
                        live_neighbors += matrix[x][y]
            if matrix[i][j] == 1 and (live_neighbors == 2 or live_neighbors == 3):
                next_gen[i][j] = 1
            elif matrix[i][j] == 0 and live_neighbors == 3:
                next_gen[i][j] = 1
    return next_gen