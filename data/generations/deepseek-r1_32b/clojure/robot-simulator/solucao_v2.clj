(ns robot-simulator)

(defn robot
  "Creates a robot at the given coordinates, facing the given direction."
  [coordinates direction]
  {:x (first coordinates) :y (second coordinates) :direction direction})

(defn simulate
  "Simulates the robot's movements based on the given instructions
  and updates its state."
  [instructions robot-state]
  (let [direction-changes {:north {:right :east, :left :west}
                          :east {:right :south, :left :north}
                          :south {:right :west, :left :east}
                          :west {:right :north, :left :south}}
        direction-deltas {:north [0 1]
                          :east [1 0]
                          :south [0 -1]
                          :west [-1 0]}]
    (reduce
      (fn [state inst]
        (case inst
          'R' (let [new-dir (get-in direction-changes [(:direction state) :right])]
                (assoc state :direction new-dir))
          'L' (let [new-dir (get-in direction-changes [(:direction state) :left])]
                (assoc state :direction new-dir))
          'A' (let [[dx dy] (get direction-deltas (:direction state))]
                (assoc state :x (+ (:x state) dx) :y (+ (:y state) dy)))
          state))
      robot-state
      instructions)))