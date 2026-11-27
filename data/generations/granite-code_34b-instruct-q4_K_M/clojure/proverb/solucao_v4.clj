(ns proverb)

(defn recite []
  (let [proverbs (fn [coll] (map (fn [x y] (str "For want of a " x " the " y " was lost.")) coll (rest coll)))]
    (concat (proverbs (butlast (first *args*))) [(str "And all for the want of a " (last (first *args*)) ".")])))