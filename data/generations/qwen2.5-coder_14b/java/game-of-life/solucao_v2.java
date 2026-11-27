class GameOfLife {
    public int[][] tick(int[][] matrix) {
        if (matrix == null || matrix.length == 0 || matrix[0].length == 0) {
            return matrix;
        }

        int rows = matrix.length;
        int cols = matrix[0].length;
        int[][] result = new int[rows][cols];

        for (int i = 0; i < rows; i++) {
            for (int j = 0; j < cols; j++) {
                int liveNeighbors = countLiveNeighbors(matrix, i, j);

                if (matrix[i][j] == 1) {
                    if (liveNeighbors == 2 || liveNeighbors == 3) {
                        result[i][j] = 1;
                    }
                } else {
                    if (liveNeighbors == 3) {
                        result[i][j] = 1;
                    }
                }
            }
        }

        return result;
    }

    private int countLiveNeighbors(int[][] matrix, int row, int col) {
        int count = 0;
        int[] rowDirections = {-1, -1, -1, 0, 0, 1, 1, 1};
        int[] colDirections = {-1, 0, 1, -1, 1, -1, 0, 1};

        for (int d = 0; d < 8; d++) {
            int newRow = row + rowDirections[d];
            int newCol = col + colDirections[d];

            if (newRow >= 0 && newRow < matrix.length && newCol >= 0 && newCol < matrix[0].length) {
                count += matrix[newRow][newCol];
            }
        }

        return count;
    }
}