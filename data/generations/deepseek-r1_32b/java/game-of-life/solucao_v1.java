class GameOfLife {
    public int[][] tick(int[][] matrix) {
        int rows = matrix.length;
        if (rows == 0) return new int[0][];
        int cols = matrix[0].length;
        int[][] nextGen = new int[rows][cols];
        
        for (int i = 0; i < rows; i++) {
            for (int j = 0; j < cols; j++) {
                int liveNeighbors = 0;
                for (int di = -1; di <= 1; di++) {
                    for (int dj = -1; dj <= 1; dj++) {
                        if (di == 0 && dj == 0) continue;
                        int ni = i + di;
                        int nj = j + dj;
                        if (ni >= 0 && ni < rows && nj >= 0 && nj < cols) {
                            if (matrix[ni][nj] == 1) {
                                liveNeighbors++;
                            }
                        }
                    }
                }
                int current = matrix[i][j];
                if (current == 1) {
                    if (liveNeighbors == 2 || liveNeighbors == 3) {
                        nextGen[i][j] = 1;
                    } else {
                        nextGen[i][j] = 0;
                    }
                } else {
                    if (liveNeighbors == 3) {
                        nextGen[i][j] = 1;
                    } else {
                        nextGen[i][j] = 0;
                    }
                }
            }
        }
        return nextGen;
    }
}