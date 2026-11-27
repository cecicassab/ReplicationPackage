def tick(matrix):
    if not matrix:
        return []
    rows = len(matrix)
    cols = len(matrix[0]) if rows > 0 else 0
    next_gen = [[0 for _ in range(cols)] for _ in range(rows)]
    deltas = [(-1, -1), (-1, 0), (-1, 1),
              (0, -1),          (0, 1),
              (1, -1), (1, 0), (1, 1)]
    for i in range(rows):
        for j in range(cols):
            count = 0
            for dx, dy in deltas:
                x = i + dx
                y = j + dy
                if 0 <= x < rows and 0 <= y < cols:
                    count += matrix[x][y]
            current = matrix[i][j]
            if current == 1:
                if count == 2 or count == 3:
                    next_gen[i][j] = 1
                else:
                    next_gen[i][j] = 0
            else:
                if count == 3:
                    next_gen[i][j] = 1
                else:
                    next_gen[i][j] = 0
    return next_gen