(ns queen-attack)

(defn board-string []
      (str "   | a | b | c | d | e | f | g | h |"
           \newline
           "---+-----------------------------"
           \newline
           "8  |   |   |   |   |   |   |   |   |"
           \newline
           "---+-----------------------------"
           \newline
           "7  |   |   |   |   |   |   |   |   |"
           \newline
           "---+-----------------------------"
           \newline
           "6  |   |   |   |   |   |   |   |   |"
           \newline
           "---+-----------------------------"
           \newline
           "5  |   |   |   | Q |   |   |   |   |"
           \newline
           "---+-----------------------------"
           \newline
           "4  |   |   |   |   |   |   |   |   |"
           \newline
           "---+-----------------------------"
           \newline
           "3  |   |   |   |   |   |   |   |   |"
           \newline
           "---+-----------------------------"
           \newline
           "2  |   |   |   |   |   |   |   |   |"
           \newline
           "---+-----------------------------"
           \newline
           "1  |   |   |   |   |   |   |   |   |"
           \newline
           "---+-----------------------------"
           \newline
           "   | a | b | c | d | e | f | g | h |"))

(defn can-attack [white black]
  (let [white-col (inc (int (first white)))
        white-row (inc (int (second white)))
        black-col (inc (int (first black)))
        black-row (inc (int (second black)))]
    (or (= white-col black-col)
        (= white-row black-row)
        (and (= (Math/abs (- white-col black-col)) (Math/abs (- white-row black-row)))
             (not= white-col black-col)
             (not= white-row black-row)))))