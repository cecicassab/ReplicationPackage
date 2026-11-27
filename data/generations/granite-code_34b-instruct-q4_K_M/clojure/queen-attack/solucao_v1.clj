(ns queen-attack)

(defn can-attack [[white-row white-col] [black-row black-col]]
  (let [white-file white-col
        black-file black-col
        white-rank white-row
        black-rank black-row
        same-file? (= white-file black-file)
        same-rank? (= white-rank black-rank)
        same-diagonal? (and (or (= (Math/abs (- white-file white-rank))
                                  (Math/abs (- black-file black-rank)))
                               (= (Math/abs (- white-file (- 7 white-rank)))
                                  (Math/abs (- black-file (- 7 black-rank))))))]
    (or same-file? same-rank? same-diagonal?)))