(ns robot-simulator)

(defn robot
  "Creates a robot at the given coordinates, facing the given direction."
  [coordinates direction]
  {:coords coordinates :dir direction})

(defn simulate
  "Simulates the robot's movements based on the given instructions
  and updates its state."
  [instructions robot-state]
  (loop [inst instructions
         state robot-state]
    (if (empty? inst)
      state
      (let [c (:coords state)
            d (:dir state)]
        (case (first inst)
          \L (recur (rest inst) {:coords c :dir (mod (dec d) 4)})
          \R (recur (rest inst) {:coords c :dir (mod (inc d) 4)})
          \A (let [new-c (case d
                           0 [(inc (first c)) (second c)]
                           1 [(first c) (inc (second c))]
                           2 [(dec (first c)) (second c)]
                           3 [(first c) (dec (second c))])]
               (recur (rest inst) {:coords new-c :dir d})))))))