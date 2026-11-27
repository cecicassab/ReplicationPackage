To solve this problem, we need to transform a given string through a series of steps that involve normalization, segmentation, and column-wise reading to produce a specific encoded output. The process includes removing non-alphabetic characters, normalizing the string, segmenting it into rows, reading it column-wise, and then formatting the result.

### Approach
1. **Normalization**: Convert the input string to lowercase and remove all non-alphabetic characters.
2. **Determine Dimensions**: Calculate the dimensions (rows and columns) for the segmentation based on the length of the normalized string.
3. **Segmentation**: Split the normalized string into rows of equal length, padding with spaces if necessary to fill the matrix.
4. **Column-wise Reading**: Read the characters column-wise from the matrix to form the encoded string.
5. **Formatting**: Split the encoded string into chunks and format them with spaces for the final output.

### Solution Code
```