(ns robot-simulator)

(def directions [:north :east :south :west])

(defn turn-right [direction]
  (nth directions (mod (+ (.indexOf directions direction) 1) 4)))

(defn turn-left [direction]
  (nth directions (mod (+ (.indexOf directions direction) 3) 4)))

(defn advance [[x y] direction]
  (case direction
    :north [x (inc y)]
    :east [(inc x) y]
    :south [x (dec y)]
    :west [(dec x) y]))

(defn robot
  "Creates a robot at the given coordinates, facing the given direction."
  [coordinates direction]
  {:coordinates coordinates :direction direction})

(defn simulate
  "Simulates the robot's movements based on the given instructions
  and updates its state."
  [instructions robot-state]
  (let [update-fn (fn [state instruction]
                    (case instruction
                      \R (update state :direction turn-right)
                      \L (update state :direction turn-left)
                      \A (update state :coordinates advance (:direction state))))]
    (reduce update-fn robot-state instructions)))