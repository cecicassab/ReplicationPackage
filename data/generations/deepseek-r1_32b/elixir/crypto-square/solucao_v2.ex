To solve this problem, we need to encode a given string by rearranging its characters into a grid and then reading the characters column-wise. The encoded string is then split into chunks of equal length, which are joined with spaces to form the final output.

### Approach
1. **Normalize the Input String**: Convert the input string to lowercase and remove all non-alphabetic characters.
2. **Determine Grid Dimensions**: Calculate the dimensions (rows and columns) of the grid. The number of rows is the integer part of the square root of the length of the normalized string. The number of columns is the ceiling of the length divided by the number of rows. Adjust the dimensions if the difference between columns and rows is more than 1.
3. **Pad the String**: If the length of the normalized string is not exactly equal to the product of rows and columns, pad the string with spaces to make it fit perfectly into the grid.
4. **Construct the Grid**: Split the padded string into rows of equal length.
5. **Read Columns**: Read the characters column-wise from the grid to form the encoded string.
6. **Chunk the Encoded String**: Split the encoded string into chunks of length equal to the number of rows and join these chunks with spaces to form the final output.

### Solution Code
```elixir
defmodule Solution do
  def encode(str) do
    normalized = String.downcase(str) |> String.replace(~r/[^a-z]/, "")
    l = String.length(normalized)
    if l == 0 do
      ""
    else
      r = floor(:math.sqrt(l