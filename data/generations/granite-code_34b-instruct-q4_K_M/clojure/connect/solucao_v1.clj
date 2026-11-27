(ns connect)

(defn connect-winner
  "Returns the winner of the given connect board."
  [board]
  (let [lines (map set (clojure.string/split-lines board))
        players (set (apply concat lines))
        o-lines (filter #(= 2 (count (clojure.set/intersection % #{\O}))) lines)
        x-lines (filter #(= 2 (count (clojure.set/intersection % #{\X}))) lines)
        o-win-lines (filter #(= 3 (count (clojure.set/intersection % #{\O}))) lines)
        x-win-lines (filter #(= 3 (count (clojure.set/intersection % #{\X}))) lines)]
    (cond
      (not= (count players) 2) nil
      (not (empty? o-win-lines)) \O
      (not (empty? x-win-lines)) \X
      (not (empty? o-lines)) \O
      (not (empty? x-lines)) \X
      :else nil)))