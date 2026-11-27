(ns proverb)

(defn recite []
  (let [proverb ["For want of a nail the shoe was lost."
                 "For want of a shoe the horse was lost."
                 "For want of a horse the rider was lost."
                 "For want of a rider the message was lost."
                 "For want of a message the battle was lost."
                 "For want of a battle the kingdom was lost."
                 "And all for the want of a nail."]]
    (fn [& args]
      (let [size (count args)
            last-index (dec size)]
        (if (pos? size)
          (doseq [i (range last-index -1 -1)]
            (println (str (get proverb i) " " (get args last-index) ".")))
          (println "And all for the want of a nail."))))))