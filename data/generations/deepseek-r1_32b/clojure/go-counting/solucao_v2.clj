To solve this problem, we need to determine the territories of stones ('O' and 'X') on a grid. Each territory is defined as a region of empty cells surrounded by stones of the same type. The goal is to count the number of empty cells in each territory and return the counts for both 'O' and 'X'.

### Approach
1. **Breadth-First Search (BFS)**: We use BFS to explore each region of empty cells. Starting from an empty cell, BFS helps us find all connected empty cells, forming a region.
2. **Surrounding Stones Check**: For each region found, we check the surrounding cells to determine if they are all of the same type ('O' or 'X'). If they are, the region is considered part of that stone's territory.
3. **Territories Counting**: We maintain a count of territories for both 'O' and 'X'. Each time we find a valid territory, we update the count accordingly.

### Solution Code
```clojure
(ns go-counting)

(defn within-bounds? [grid x y]
  (let [height (count grid)
        width (count (first grid))]
    (and (>= x 0) (< x width)
         (>= y 0) (< y height))))

(defn empty-cell? [grid x y]
  (let [cell (nth (nth grid y) x)]
    (not (or (= cell \O) (= cell \X)))))

(defn bfs [grid x y visited]
  (when (within-bounds? grid x y)
    (let [cell (nth (nth grid y) x)]
      (when (empty-cell? grid x y)
        (let [queue (clojure.lang.PersistentQueue/EMPTY)
              region []]
          (enqueue queue [x y])
          (aset visited y x true)
          (loop