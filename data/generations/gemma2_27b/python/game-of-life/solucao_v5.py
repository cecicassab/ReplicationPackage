def tick(matrix):
    rows = len(matrix)
    cols = len(matrix[0])
    new_matrix = [[0 for _ in range(cols)] for _ in range(rows)]

    for i in range(rows):
        for j in range(cols):
            live_neighbors = 0
            for x in range(max(0, i - 1), min(rows, i + 2)):
                for y in range(max(0, j - 1), min(cols, j + 2)):
                    if (x != i or y != j) and matrix[x][y] == 1:
                        live_neighbors += 1

            if matrix[i][j] == 1 and (live_neighbors == 2 or live_neighbors == 3):
                new_matrix[i][j] = 1
            elif matrix[i][j] == 0 and live_neighbors == 3:
                new_matrix[i][j] = 1

    return new_matrix