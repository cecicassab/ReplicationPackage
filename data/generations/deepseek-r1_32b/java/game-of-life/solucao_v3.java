class GameOfLife {
    public int[][] tick(int[][] matrix) {
        int rows = matrix.length;
        if (rows == 0) {
            return new int[0][];
        }
        int cols = matrix[0].length;
        int[][] nextGen = new int[rows][cols];
        int[][] deltas = {{-1, -1}, {-1, 0}, {-1, 1},
                          {0, -1},          {0, 1},
                          {1, -1},  {1, 0}, {1, 1}};
        
        for (int i = 0; i < rows; i++) {
            for (int j = 0; j < cols; j++) {
                int liveNeighbors = 0;
                for (int[] delta : deltas) {
                    int x = i + delta[0];
                    int y = j + delta[1];
                    if (x >= 0 && x < rows && y >= 0 && y < cols) {
                        liveNeighbors += matrix[x][y];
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