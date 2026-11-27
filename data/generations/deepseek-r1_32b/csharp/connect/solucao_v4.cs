To solve this problem, we need to determine the winner of a game played on a grid where players 'O' and 'X' take turns to mark cells. The goal is to check if 'O' has a path from the top row to the bottom row or if 'X' has a path from the leftmost column to the rightmost column. 

### Approach
1. **Grid Parsing**: Convert the input string array into a grid of characters where each cell is represented by a single character.
2. **Breadth-First Search (