(ns queen-attack)

(defn board-string []
  "Returns a string representation of a chessboard."
  (apply str (repeat 8 (apply str (repeat 8 ".")))))

(defn can-attack [white-queen black-queen]
  "Determines if two queens on a chessboard can attack each other.

  Args:
    white-queen: A vector representing the white queen's position (column, row).
    black-queen: A vector representing the black queen's position (column, row).

  Returns:
    true if the queens can attack each other, false otherwise."
  (let [same-row? (= (first white-queen) (first black-queen))
        same-col? (= (second white-queen) (second black-queen))
        same-diagonal? (= (- (second white-queen) (second black-queen))
                         (- (first white-queen) (first black-queen)))]
    (or same-row? same-col? same-diagonal?)))