(ns robot-simulator)

(def right-turns {:north :east, :east :south, :south :west, :west :north})
(def left-turns {:north :west, :east :north, :south :east, :west :south})
(def direction-deltas
  {:north [0 1]
   :east [1 0]
   :south [0 -1]
   :west [-1 0]})

(defn robot
  "Creates a robot at the given coordinates, facing the given direction."
  [coordinates direction]
  {:x (first coordinates)
   :y (second coordinates)
   :direction direction})

(defn simulate
  "Simulates the robot's movements based on the given instructions
  and updates its state."
  [instructions robot-state]
  (reduce (fn [state inst]
            (case inst
              \R (assoc state :direction (right-turns (state :direction)))
              \L (assoc state :direction (left-turns (state :direction)))
              \A (let [delta (get direction-deltas (state :direction))]
                   (assoc state :x (+ (state :x) (first delta)) :y (+ (state :y) (second delta))))
              state))
          robot-state
          instructions))