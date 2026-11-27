(ns proverb)

(defn recite
  ([] [])
  ([[a & as]] [])
  ([[a & as] [b & bs]]
   (if (empty? as)
     [(str "For want of a " a " the " b " was lost.")
      "And all for the want of a " a "."]
     (let [c (first as)
           cs (rest as)]
       (if (empty? bs)
         [(str "For want of a " a " the " b " was lost.")
          (str "For want of a " b " the " c " was lost.")
          "And all for the want of a " a "."]
         (let [d (first bs)
               ds (rest bs)]
           [(str "For want of a " a " the " b " was lost.")
            (str "For want of a " b " the " c " was lost.")
            (str "For want of a " c " the " d " was lost.")
            (recur as bs)]))))))