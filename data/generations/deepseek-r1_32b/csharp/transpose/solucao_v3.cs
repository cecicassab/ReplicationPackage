To solve this problem, we need to transpose a given matrix of strings. Each string represents a row in the matrix, and our task is to convert each column of the matrix into a row in the resulting transposed matrix. Additionally, we need to handle cases where the rows have different lengths by padding the shorter rows with spaces to ensure all rows have the same length before transposing.

### Approach
1. **Split the Input**: The input string is split into individual rows using the newline character as the delimiter.