(ns poker)

(defn best-hands [hands]
  (letfn [(hand-value [hand]
             (let [cards (map (fn [[rank suit]] [rank (case suit
                                                   \C :clubs
                                                   \D :diamonds
                                                   \H :hearts
                                                   \S :spades)])
                              hand)]
               (cond
                 (= (count (distinct (map first cards))) 5) (if (sorted? (map first cards)) :straight-flush :flush)
                 (= (count (distinct (map second cards))) 1) :four-of-a-kind
                 (and (sorted? (map first cards)) (not= (first (map first cards)) (last (map first cards)))) :straight
                 (= (count (distinct (map first cards))) 2) (if (and (contains? (set (map first cards)) 2) (contains? (set (map first cards)) 3)) :full-house :two-pairs)
                 (= (count (distinct (map first cards))) 3) (if (contains? (set (map first cards)) 3) :three-of-a-kind :one-pair)
                 :high-card)))
           compare-hands [h1 h2]
           (let [v1 (hand-value h1)
                 v2 (hand-value h2)]
             (cond
               (not= v1 v2) (if (> v1 v2) h1 h2)
               :else (let [c1 (map first h1)
                           c2 (map first h2)]
                       (loop [i 0]
                         (if (>= i 5)
                           h1
                           (let [ci1 (nth c1 i)
                                 ci2 (nth c2 i)]
                             (if (not= ci1 ci2)
                               (if (> ci1 ci2) h1 h2)
                               (recur (inc i)))))))))]
    (reduce compare-hands hands)))