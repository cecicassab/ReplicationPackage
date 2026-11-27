To solve this problem, we need to encode a given plaintext string into a specific cipher format. The process involves normalizing the input, determining the dimensions of a grid, constructing the grid, reading it column-wise to form the ciphertext, and then formatting the result into chunks.

### Approach
1. **Normalization**: Convert the input string to lowercase and remove all non-alphabetic characters.
2. **Grid Dimensions**: Calculate the dimensions (rows `r` and columns `c`) of the grid based on the length of the normalized string. The grid should be as close to a square as possible.
3. **Padding**: If the normalized string's length is not a perfect square, pad it with spaces to make its length equal to `r * c`.
4. **Construct Ciphertext**: Read the characters column-wise from the grid to form the ciphertext.
5. **Chunk Formatting**: Split the ciphertext into `c` chunks, each of length `r`, and join these chunks with spaces to form the final encoded string.

### Solution Code
```java
import java.util.Collections;

public class CryptoSquare {
    private String ciphertext;

    public CryptoSquare(String plaintext) {
        String normalized = plaintext.replaceAll("[^a-zA-Z]", "").toLowerCase();
        int len = normalized.length();

        int r = (int) Math.sqrt(len);
        int c;

        if (r * r >= len) {
            c = r;
        } else if ((r + 1) * r >= len) {
            c = r + 1;
        } else {
            r++;
            c = r;
        }

        int total = r * c;
        if (normalized.length() < total) {
            StringBuilder sb = new StringBuilder(normalized);
            while (sb