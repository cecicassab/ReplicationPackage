def tick(matrix):
    rows = len(matrix)
    cols = len(matrix[0])
    new_matrix = [[0 for _ in range(cols)] for _ in range(rows)]

    def count_live_neighbors(row, col):
        count = 0
        for i in range(max(0, row - 1), min(rows, row + 2)):
            for j in range(max(0, col - 1), min(cols, col + 2)):
                if (i, j) != (row, col) and matrix[i][j] == 1:
                    count += 1
        return count

    for row in range(rows):
        for col in range(cols):
            live_neighbors = count_live_neighbors(row, col)
            if matrix[row][col] == 1 and (live_neighbors == 2 or live_neighbors == 3):
                new_matrix[row][col] = 1
            elif matrix[row][col] == 0 and live_neighbors == 3:
                new_matrix[row][col] = 1

    return new_matrix