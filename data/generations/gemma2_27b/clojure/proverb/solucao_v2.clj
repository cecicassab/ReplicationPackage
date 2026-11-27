(defn recite [items]
  (let [pairs (partition 2 items)
        last-item (last items)]
    (concat
      (for [[a b] pairs]
        (str "For want of a " a " the " b " was lost."))
      [(str "And all for the want of a " last-item ".")])))