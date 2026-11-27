(ns killer-sudoku-helper
  (:require [clojure.math.combinatorics :as combo]))

(defn combinations
  "Returns the valid combinations for a given cage."
  [cage]
  (let [sum (:sum cage)
        size (:size cage)
        excluded (or (:excluded cage) #{})
        all-combos (combo/combinations (range 1 10) size)]
    (->> all-combos
         (filter (fn [combo] (= sum (apply + combo))))
         (filter (fn [combo] (every? (fn [d] (not (contains? excluded d))) combo)))))