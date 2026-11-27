def tick(matrix):
    rows, cols = len(matrix), len(matrix[0])
    directions = [(-1, -1), (-1, 0), (-1, 1), (0, -1), (0, 1), (1, -1), (1, 0), (1, 1)]
    
    def count_live_neighbors(r, c):
        count = 0
        for dr, dc in directions:
            nr, nc = r + dr, c + dc
            if 0 <= nr < rows and 0 <= nc < cols and matrix[nr][nc] == 1:
                count += 1
        return count
    
    next_generation = [[0] * cols for _ in range(rows)]
    
    for r in range(rows):
        for c in range(cols):
            live_neighbors = count_live_neighbors(r, c)
            if matrix[r][c] == 1 and (live_neighbors == 2 or live_neighbors == 3):
                next_generation[r][c] = 1
            elif matrix[r][c] == 0 and live_neighbors == 3:
                next_generation[r][c] = 1
    
    return next_generation