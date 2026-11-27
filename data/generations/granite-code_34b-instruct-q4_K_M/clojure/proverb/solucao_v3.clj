(ns proverb)

(defn recite
  ([] [])
  ([[a & as]] [])
  ([[a & as] [b & bs]]
   (if (empty? as)
     [(str "For want of a " a " the " b " was lost.")
      "And all for the want of a " a "."]
     (str "For want of a " a " the " b " was lost."
          "\n" (recite as bs))))
  ([[a & as] [b & bs] [c & cs]]
   (if (empty? as)
     [(str "For want of a " a " the " b " was lost.")
      (str "For want of a " b " the " c " was lost.")
      "And all for the want of a " a "."]
     (str "For want of a " a " the " b " was lost."
          "\n" (recite as bs cs))))
  ([[a & as] [b & bs] [c & cs] & more]
   (if (empty? as)
     [(str "For want of a " a " the " b " was lost.")
      (str "For want of a " b " the " c " was lost.")
      (recite more)]
     (str "For want of a " a " the " b " was lost."
          "\n" (recite as bs cs more)))))