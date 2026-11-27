(ns robot-simulator)

(def direction->index
  {:north 0, :east 1, :south 2, :west 3})

(def direction->delta
  {:north [0 1], :east [1 0], :south [0 -1], :west [-1 0]})

(def directions [:north :east :south :west])

(defn robot
  "Creates a robot at the given coordinates, facing the given direction."
  [coordinates direction]
  {:x (first coordinates), :y (second coordinates), :direction direction})

(defn simulate
  "Simulates the robot's movements based on the given instructions
  and updates its state."
  [instructions robot-state]
  (reduce (fn [state inst]
            (case inst
              \R (let [current-dir (:direction state)
                       index (direction->index current-dir)
                       new-index (mod (inc index) 4)]
                   (assoc state :direction (nth directions new-index)))
              \L (let [current-dir (:direction state)
                       index (direction->index current-dir)
                       new-index (mod (dec index) 4)]
                   (assoc state :direction (nth directions new-index)))
              \A (let [delta (direction->delta (:direction state))
                       dx (first delta)
                       dy (second delta)]
                   (assoc state :x (+ (:x state) dx) :y (+ (:y state) dy)))
              state)) robot-state instructions))