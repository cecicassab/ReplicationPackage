class GameOfLife {
    public int[][] tick(int[][] matrix) {
        int rows = matrix.length;
        if (rows == 0) return new int[0][];
        int cols = matrix[0].length;
        int[][] nextGen = new int[rows][cols];
        int[] dr = {-1, -1, -1, 0, 0, 1, 1, 1};
        int[] dc = {-1, 0, 1, -1, 1, -1, 0, 1};
        
        for (int i = 0; i < rows; i++) {
            for (int j = 0; j < cols; j++) {
                int liveNeighbors = 0;
                for (int k = 0; k < 8; k++) {
                    int ni = i + dr[k];
                    int nj = j + dc[k];
                    if (ni >= 0 && ni < rows && nj >= 0 && nj < cols) {
                        if (matrix[ni][nj] == 1) {
                            liveNeighbors++;
                        }
                    }
                }
                if (matrix[i][j] == 1) {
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