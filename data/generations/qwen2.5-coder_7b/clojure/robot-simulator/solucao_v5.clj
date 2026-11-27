(ns robot-simulator)

(def directions [:north :east :south :west])

(defn turn-right [direction]
  (let [index (.indexOf directions direction)]
    (if (= index 3)
      (first directions)
      (nth directions (inc index)))))

(defn turn-left [direction]
  (let [index (.indexOf directions direction)]
    (if (= index 0)
      (last directions)
      (nth directions (dec index)))))

(defn advance [coordinates direction]
  (case direction
    :north [(first coordinates) (+ (second coordinates) 1)]
    :east [(+ (first coordinates) 1) (second coordinates)]
    :south [(first coordinates) (- (second coordinates) 1)]
    :west [(- (first coordinates) 1) (second coordinates)]))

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
              \A (assoc robot :coordinates (advance (:coordinates robot) (:direction robot)))))
          robot-state
          instructions))