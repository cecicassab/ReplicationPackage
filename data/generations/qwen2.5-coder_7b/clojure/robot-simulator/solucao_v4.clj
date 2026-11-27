(ns robot-simulator)

(def directions [:north :east :south :west])

(defn turn-right [direction]
  (let [index (.indexOf directions direction)]
    (directions (mod (inc index) 4))))

(defn turn-left [direction]
  (let [index (.indexOf directions direction)]
    (directions (mod (dec index) 4))))

(defn advance [direction {x :x y :y}]
  (case direction
    :north {:x x :y (inc y)}
    :east {:x (inc x) :y y}
    :south {:x x :y (dec y)}
    :west {:x (dec x) :y y}))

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
              \R (assoc robot :direction (turn-right (:direction robot)))
              \L (assoc robot :direction (turn-left (:direction robot)))
              \A (advance (:direction robot) (:coordinates robot))))
          robot-state
          instructions))