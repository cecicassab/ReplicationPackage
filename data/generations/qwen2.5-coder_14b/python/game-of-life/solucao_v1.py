def tick(matrix):
    if not matrix or not matrix[0]:
        return matrix
    
    rows, cols = len(matrix), len(matrix[0])
    next_matrix = [[0] * cols for _ in range(rows)]
    
    for r in range(rows):
        for c in range(cols):
            live_neighbors = 0
            for dr in [-1, 0, 1]:
                for dc in [-1, 0, 1]:
                    if dr == 0 and dc == 0:
                        continue
                    nr, nc = r + dr, c + dc
                    if 0 <= nr < rows and 0 <= nc < cols and matrix[nr][nc] == 1:
                        live_neighbors += 1
            
            if matrix[r][c] == 1:
                if live_neighbors == 2 or live_neighbors == 3:
                    next_matrix[r][c] = 1
            else:
                if live_neighbors == 3:
                    next_matrix[r][c] = 1
    
    return next_matrix