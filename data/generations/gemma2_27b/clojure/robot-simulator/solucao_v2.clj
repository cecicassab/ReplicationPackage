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
       \R (update robot-state :direction #(case % :north :east :east :south :south :west :west :north))
       \L (update robot-state :direction #(case % :north :west :west :south :south :east :east :north))
       \A (let [direction (:direction robot-state)
                x (:coordinates robot-state 0)
                y (:coordinates robot-state 1)]
            (case direction
              :north (assoc robot-state :coordinates [x (inc y)])
              :east (assoc robot-state :coordinates [(inc x) y])
              :south (assoc robot-state :coordinates [x (dec y)])
              :west (assoc robot-state :coordinates [(dec x) y])))))
   robot-state
   instructions))