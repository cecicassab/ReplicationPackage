(ns robot-simulator)

(defn robot
  "Creates a robot at the given coordinates, facing the given direction."
  [coordinates direction]
  {:coords coordinates :dir direction})

(defn simulate
  "Simulates the robot's movements based on the given instructions
  and updates its state."
  [instructions robot-state]
  (loop [state robot-state
         insts instructions]
    (if (empty? insts)
      state
      (let [inst (first insts)]
        (recur (case inst
                 \L (update state :dir #(mod (inc %) 4))
                 \R (update state :dir #(mod (dec %) 4))
                 \A (let [dir (:dir state)
                          x (first (:coords state))
                          y (second (:coords state))]
                      (update state :coords
                              #(case dir
                                 0 [(inc x) y]
                                 1 [x (inc y)]
                                 2 [(dec x) y]
                                 3 [x (dec y)])))
                 state)
               (rest insts))))))