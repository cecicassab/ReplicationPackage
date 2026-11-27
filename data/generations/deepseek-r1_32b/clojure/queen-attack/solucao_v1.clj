(ns queen-attack)

(defn can-attack [q1 q2]
  (let [c1 (-> q1 first (Character/toLowerCase) (- (int \a)))
        r1 (- 8 (Integer/parseInt (str (second q1))))
        c2 (-> q2 first (Character/toLowerCase) (- (int \a)))
        r2 (- 8 (Integer/parseInt (str (second q2))))]

    (or (= c1 c2)
        (= r1 r2)
        (= (Math/abs (- c1 c2)) (Math/abs (- r1 r2))))))