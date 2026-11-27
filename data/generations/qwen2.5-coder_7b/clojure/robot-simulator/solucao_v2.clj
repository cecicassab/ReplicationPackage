(ns robot-simulator)

(def directions [:north :east :south :west])

(defn turn-right [direction]
  (let [index (.indexOf directions direction)]
    (directions (mod (inc index) 4))))

(defn turn-left [direction]
  (let [index (.indexOf directions direction)]
    (directions (mod (dec index) 4))))

(defn advance [coordinates direction]
  (case direction
    :north [(first coordinates) (inc (second coordinates))]
    :east [(inc (first coordinates)) (second coordinates)]
    :south [(first coordinates) (dec (second coordinates))]
    :west [(dec (first coordinates)) (second coordinates)]))

(defn robot
  "Creates a robot at the given coordinates, facing the given direction."
  [coordinates direction]
  {:coordinates coordinates :direction direction})

(defn simulate
  "Simulates the robot's movements based on the given instructions
  and updates its state."
  [instructions robot-state]
  (reduce (fn [robot instruction]
            (case instruction
              \R (update robot :direction turn-right)
              \L (update robot :direction turn-left)
              \A (update robot :coordinates advance (:direction robot))))
          robot-state
          instructions))