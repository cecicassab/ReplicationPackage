(ns queen-attack)

(defn board-string [white black]
      (str
        "  0  |  1  |  2  |  3  |  4  |  5  |  6  |  7  \n"
        "-------------------------------\n"
        "  8  |  " (if (= (first white) 0) \". (first white)) "  |  " (if (= (second white) 0) \". (second white)) "  |  " (if (= (nth white 2) 0) \". (nth white 2)) "  |  " (if (= (nth white 3) 0) \". (nth white 3)) "  |  " (if (= (nth white 4) 0) \". (nth white 4)) "  |  " (if (= (nth white 5) 0) \". (nth white 5)) "  |  " (if (= (nth white 6) 0) \". (nth white 6)) "  \n"
        "-------------------------------\n"
        "  9  |  " (if (= (first black) 0) \". (first black)) "  |  " (if (= (second black) 0) \". (second black)) "  |  " (if (= (nth black 2) 0) \". (nth black 2)) "  |  " (if (= (nth black 3) 0) \". (nth black 3)) "  |  " (if (= (nth black 4) 0) \". (nth black 4)) "  |  " (if (= (nth black 5) 0) \". (nth black 5)) "  |  " (if (= (nth black 6) 0) \". (nth black 6)) "  \n"
        "-------------------------------\n"
        " 10  | 11  | 12  | 13  | 14  | 15  | 16  | 17  \n"))

(defn can-attack [white black]
  (let [white-x (first white)
        white-y (second white)
        black-x (first black)
        black-y (second black)]
    (or
      (= white-x black-x)
      (= white-y black-y)
      (and
        (or
          (and
            (>= white-x black-x)
            (>= white-y black-y))
          (and
            (<= white-x black-x)
            (<= white-y black-y)))
        (or
          (and
            (>= (+ white-x white-y) (+ black-x black-y))
            (<= (- white-x white-y) (- black-x black-y)))
          (and
            (<= (+ white-x white-y) (+ black-x black-y))
            (>= (- white-x white-y) (- black-x black-y))))))))