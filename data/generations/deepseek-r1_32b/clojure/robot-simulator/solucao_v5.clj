(ns robot-simulator)

(def directions [:north :east :south :west])
(def direction-index {:north 0, :east 1, :south 2, :west 3})

(defn robot
  "Creates a robot at the given coordinates, facing the given direction."
  [coordinates direction]
  {:position coordinates, :direction direction})

(defn simulate
  "Simulates the robot's movements based on the given instructions
  and updates its state."
  [instructions robot-state]
  (reduce (fn [state inst]
            (case inst
              'R' (let [current-dir (:direction state)
                        index (get direction-index current-dir)
                        new-index (mod (index + 1) 4)
                        new-dir (nth directions new-index)]
                    (assoc state :direction new-dir))
              'L' (let [current-dir (:direction state)
                        index (get direction-index current-dir)
                        new-index (mod (index - 1) 4)
                        new-dir (nth directions new-index)]
                    (assoc state :direction new-dir))
              'A' (let [current-dir (:direction state)
                        [x y] (:position state)]
                    (case current-dir
                      :north (assoc state :position [x (y + 1)])
                      :east (assoc state :position [(x + 1) y])
                      :south (assoc state :position [x (y - 1)])
                      :west (assoc state :position [(x - 1) y])))
              state))
          robot-state
          instructions))