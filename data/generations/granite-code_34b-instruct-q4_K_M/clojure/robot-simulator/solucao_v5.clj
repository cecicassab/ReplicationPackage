(ns robot-simulator)

(defn robot
  "Creates a robot at the given coordinates, facing the given direction."
  [coordinates direction]
  {:coords coordinates :dir direction})

(defn simulate
  "Simulates the robot's movements based on the given instructions
  and updates its state."
  [instructions robot-state]
  (loop [state robot-state
         inst instructions]
    (if (empty? inst)
      state
      (let [action (first inst)]
        (recur (move state action) (rest inst))))))

(defn move
  [state action]
  (let [coords (:coords state)
        dir (:dir state)]
    (case action
      \L (turn-left state)
      \R (turn-right state)
      \A (advance state))))

(defn turn-right
  [state]
  (let [dir (:dir state)]
    (assoc state :dir (get {:n :e :e :s :s :w :w :n} dir))))

(defn turn-left
  [state]
  (let [dir (:dir state)]
    (assoc state :dir (get {:n :w :w :s :s :e :e :n} dir))))

(defn advance
  [state]
  (let [coords (:coords state)
        dir (:dir state)]
    (assoc state :coords (get-new-coords coords dir))))

(defn get-new-coords
  [coords dir]
  (let [x (first coords)
        y (second coords)]
    (case dir
      :n [(+ x 0) (+ y 1)]
      :e [(+ x 1) (+ y 0)]
      :s [(+ x 0) (+ y -1)]
      :w [(+ x -1) (+ y 0)])))