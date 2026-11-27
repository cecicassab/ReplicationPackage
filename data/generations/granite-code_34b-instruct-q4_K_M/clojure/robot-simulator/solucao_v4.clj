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
      (recur (rest inst) (case i
                           \L (update state :dir #(mod (inc %) 4))
                           \R (update state :dir #(mod (dec %) 4))
                           \A (let [[x y] (:coords state)
                                    [dx dy] (case (:dir state)
                                              0 [0 1] ; north
                                              1 [1 0] ; east
                                              2 [0 -1] ; south
                                              3 [-1 0] ; west
                                              )] ; default, should never happen
                                {:coords [(+ x dx) (+ y dy)] :dir (:dir state)})))
      state)))