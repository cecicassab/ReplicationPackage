def tick(matrix):
    if not matrix or not matrix[0]:
        return matrix
    
    rows, cols = len(matrix), len(matrix[0])
    new_matrix = [[0] * cols for _ in range(rows)]
    
    for r in range(rows):
        for c in range(cols):
            live_neighbors = 0
            for i in range(max(0, r-1), min(rows, r+2)):
                for j in range(max(0, c-1), min(cols, c+2)):
                    if (i, j) != (r, c) and matrix[i][j] == 1:
                        live_neighbors += 1
            
            if matrix[r][c] == 1:
                if live_neighbors in (2, 3):
                    new_matrix[r][c] = 1
            else:
                if live_neighbors == 3:
                    new_matrix[r][c] = 1
    
    return new_matrix