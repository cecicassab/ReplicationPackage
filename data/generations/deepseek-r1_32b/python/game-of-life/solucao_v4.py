def tick(matrix):
    if not matrix:
        return []
    rows = len(matrix)
    cols = len(matrix[0])
    next_matrix = [[0 for _ in range(cols)] for _ in range(rows)]
    for i in range(rows):
        for j in range(cols):
            count = 0
            for di in (-1, 0, 1):
                for dj in (-1, 0, 1):
                    if di == 0 and dj == 0:
                        continue
                    ni = i + di
                    nj = j + dj
                    if 0 <= ni < rows and 0 <= nj < cols:
                        count += matrix[ni][nj]
            current = matrix[i][j]
            if current == 1:
                if count == 2 or count == 3:
                    next_matrix[i][j] = 1
                else:
                    next_matrix[i][j] = 0
            else:
                if count == 3:
                    next_matrix[i][j] = 1
                else:
                    next_matrix[i][j] = 0
    return next_matrix