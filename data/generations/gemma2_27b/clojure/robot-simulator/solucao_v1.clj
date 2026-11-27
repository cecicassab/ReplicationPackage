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
       \R (update robot-state :direction #(cycle [:north :east :south :west]) (get robot-state :direction)))
       \L (update robot-state :direction #(cycle [:west :south :east :north]) (get robot-state :direction)))
       \A (let [direction (get robot-state :direction)
                [x y] (get robot-state :coordinates)]
            (case direction
              :north (assoc robot-state :coordinates [x (inc y)])
              :east (assoc robot-state :coordinates [(inc x) y])
              :south (assoc robot-state :coordinates [x (dec y)])
              :west (assoc robot-state :coordinates [(dec x) y])))))
   robot-state
   instructions))