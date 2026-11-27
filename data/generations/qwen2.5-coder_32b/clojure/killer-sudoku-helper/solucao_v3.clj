(ns killer-sudoku-helper)

(defn combinations
  "Returns the valid combinations for a given cage."
  [cage]
  (let [{:keys [sum size excluded]} cage
        digits (remove #(contains? excluded %) (range 1 10))]
    (->> (combinatorics/combinations digits size)
         (filter #(= sum (apply + %)))
         sort)))

(require '[clojure.math.combinatorics :as combinatorics])