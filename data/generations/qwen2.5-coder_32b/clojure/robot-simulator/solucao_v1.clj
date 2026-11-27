(ns robot-simulator)

(defn robot
  "Creates a robot at the given coordinates, facing the given direction."
  [coordinates direction]
  {:coordinates coordinates :direction direction})

(defn simulate
  "Simulates the robot's movements based on the given instructions
  and updates its state."
  [instructions robot-state]
  (let [directions [:north :east :south :west]
        turn-right (fn [dir] (nth directions (mod (inc (.indexOf directions dir)) 4)))
        turn-left (fn [dir] (nth directions (mod (dec (.indexOf directions dir)) 4)))
        advance (fn [{:keys [coordinates direction]}]
                  (let [[x y] coordinates]
                    (case direction
                      :north (robot [x (inc y)] direction)
                      :east (robot [(inc x) y] direction)
                      :south (robot [x (dec y)] direction)
                      :west (robot [(dec x) y] direction))))
        process-instruction (fn [state instruction]
                              (case instruction
                                \R (update state :direction turn-right)
                                \L (update state :direction turn-left)
                                \A (advance state)))]
    (reduce process-instruction robot-state instructions)))