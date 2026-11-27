(ns robot-simulator)

(def directions [:north :east :south :west])

(defn turn-right [direction]
  (nth directions (mod (+ (.indexOf directions direction) 1) 4)))

(defn turn-left [direction]
  (nth directions (mod (+ (.indexOf directions direction) 3) 4)))

(defn advance [{:keys [x y direction]}]
  (case direction
    :north {:x x :y (inc y) :direction direction}
    :east {:x (inc x) :y y :direction direction}
    :south {:x x :y (dec y) :direction direction}
    :west {:x (dec x) :y y :direction direction}))

(defn robot
  "Creates a robot at the given coordinates, facing the given direction."
  [coordinates direction]
  {:x (first coordinates) :y (second coordinates) :direction direction})

(defn simulate
  "Simulates the robot's movements based on the given instructions
  and updates its state."
  [instructions robot-state]
  (reduce (fn [state instruction]
            (case instruction
              \R (update state :direction turn-right)
              \L (update state :direction turn-left)
              \A (advance state)))
          robot-state
          instructions))