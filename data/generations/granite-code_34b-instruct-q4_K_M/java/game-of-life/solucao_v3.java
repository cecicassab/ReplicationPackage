class GameOfLife {
    public int[][] tick(int[][] matrix){
        int m = matrix.length;
        int n = matrix[0].length;
        int[][] result = new int[m][n];
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                int count = 0;
                for (int x = -1; x <= 1; x++) {
                    for (int y = -1; y <= 1; y++) {
                        if (x == 0 && y == 0) continue;
                        int newX = i + x;
                        int newY = j + y;
                        if (newX >= 0 && newX < m && newY >= 0 && newY < n) {
                            count += matrix[newX][newY];
                        }
                    }
                }
                if (matrix[i][j] == 1 && (count == 2 || count == 3)) {
                    result[i][j] = 1;
                } else if (matrix[i][j] == 0 && count == 3) {
                    result[i][j] = 1;
                }
            }
        }
        return result;
    }
}