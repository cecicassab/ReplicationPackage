class GameOfLife {
    public int[][] tick(int[][] matrix) {
        int m = matrix.length;
        int n = matrix[0].length;
        int[][] next = new int[m][n];
        for (int i = 0; i < m; i++) {
            for (int j = 0; j < n; j++) {
                int lives = 0;
                for (int x = -1; x <= 1; x++) {
                    for (int y = -1; y <= 1; y++) {
                        if (x == 0 && y == 0) continue;
                        int ni = i + x;
                        int nj = j + y;
                        if (ni >= 0 && ni < m && nj >= 0 && nj < n) {
                            lives += matrix[ni][nj];
                        }
                    }
                }
                if (lives == 3 || (lives == 2 && matrix[i][j] == 1)) {
                    next[i][j] = 1;
                }
            }
        }
        return next;
    }
}