(ns robot-simulator)

(defn robot
  "Creates a robot at the given coordinates, facing the given direction."
  [coordinates direction]
  {:coordinates coordinates :direction direction})

(defn simulate
  "Simulates the robot's movements based on the given instructions
  and updates its state."
  [instructions robot-state]
  (reduce
   (fn [robot-state instruction]
     (case instruction
       \R (update robot-state :direction (fn [dir] (case dir
                                                       :north :east
                                                       :east :south
                                                       :south :west
                                                       :west :north)))
       \L (update robot-state :direction (fn [dir] (case dir
                                                       :north :west
                                                       :west :south
                                                       :south :east
                                                       :east :north)))
       \A (update robot-state :coordinates
                  (fn [coords]
                    (case (:direction robot-state)
                      :north [(inc (first coords)) (second coords)]
                      :east [(first coords) (inc (second coords))]
                      :south [(dec (first coords)) (second coords)]
                      :west [(first coords) (dec (second coords))])))
       robot-state))
   robot-state
   instructions))