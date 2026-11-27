class CollatzCalculator {

    int computeStepCount(int start) {
        if (start <= 0) {
            throw new IllegalArgumentException("Input must be a positive integer.");
        }

        int stepCount = 0;
        while (start != 1) {
            if (start % 2 == 0) {
                start = start / 2;
            } else {
                start = 3 * start + 1;
            }
            stepCount++;
        }
        return stepCount;
    }

}