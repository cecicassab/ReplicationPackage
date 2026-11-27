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
    (if-let [i (first inst)]
      (let [new-state (case i
                        \R (update state :dir #(mod (inc %) 4))
                        \L (update state :dir #(mod (dec %) 4))
                        \A (let [dir (:dir state)
                                 x (first (:coords state))
                                 y (second (:coords state))]
                             (case dir
                               0 {:coords [x (inc y)] :dir dir}
                               1 {:coords [(inc x) y] :dir dir}
                               2 {:coords [x (dec y)] :dir dir}
                               3 {:coords [(dec x) y] :dir dir})))]
        (recur (rest inst) new-state))
      state)))