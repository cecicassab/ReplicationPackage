(ns queen-attack)

(defn can-attack [[white-row white-col] [black-row black-col]]
  (or (= white-row black-row)
      (= white-col black-col)
      (= (Math/abs (- white-row black-row)) (Math/abs (- white-col black-col)))))