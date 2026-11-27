class GameOfLife {
    public int[][] tick(int[][] matrix){
        int[][] next = new int[matrix.length][matrix[0].length];
        for (int i = 0; i < matrix.length; i++) {
            for (int j = 0; j < matrix[0].length; j++) {
                int count = 0;
                for (int x = -1; x <= 1; x++) {
                    for (int y = -1; y <= 1; y++) {
                        if (x == 0 && y == 0) continue;
                        if (i + x < 0 || i + x >= matrix.length || j + y < 0 || j + y >= matrix[0].length) continue;
                        count += matrix[i + x][j + y];
                    }
                }
                if (matrix[i][j] == 1) {
                    if (count == 2 || count == 3) {
                        next[i][j] = 1;
                    }
                } else {
                    if (count == 3) {
                        next[i][j] = 1;
                    }
                }
            }
        }
        return next;
    }
}