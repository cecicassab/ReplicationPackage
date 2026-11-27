def tick(matrix):
    if not matrix or not matrix[0]:
        return matrix

    rows, cols = len(matrix), len(matrix[0])
    new_matrix = [[0] * cols for _ in range(rows)]

    def count_live_neighbors(r, c):
        count = 0
        for i in range(max(0, r-1), min(rows, r+2)):
            for j in range(max(0, c-1), min(cols, c+2)):
                if (i, j) != (r, c) and matrix[i][j] == 1:
                    count += 1
        return count

    for r in range(rows):
        for c in range(cols):
            live_neighbors = count_live_neighbors(r, c)
            if matrix[r][c] == 1 and live_neighbors in (2, 3):
                new_matrix[r][c] = 1
            elif matrix[r][c] == 0 and live_neighbors == 3:
                new_matrix[r][c] = 1

    return new_matrix