class GameOfLife {
    public int[][] tick(int[][] matrix) {
        int rows = matrix.length;
        int cols = matrix[0].length;
        int[][] nextGen = new int[rows][cols];

        for (int i = 0; i < rows; i++) {
            for (int j = 0; j < cols; j++) {
                int liveNeighbors = countLiveNeighbors(matrix, i, j);
                if (matrix[i][j] == 1) { // Live cell
                    if (liveNeighbors == 2 || liveNeighbors == 3) {
                        nextGen[i][j] = 1;
                    }
                } else { // Dead cell
                    if (liveNeighbors == 3) {
                        nextGen[i][j] = 1;
                    }
                }
            }
        }
        return nextGen;
    }

    private int countLiveNeighbors(int[][] matrix, int row, int col) {
        int count = 0;
        for (int i = row - 1; i <= row + 1; i++) {
            for (int j = col - 1; j <= col + 1; j++) {
                if (i >= 0 && i < matrix.length && j >= 0 && j < matrix[0].length && (i != row || j != col)) {
                    count += matrix[i][j];
                }
            }
        }
        return count;
    }
}