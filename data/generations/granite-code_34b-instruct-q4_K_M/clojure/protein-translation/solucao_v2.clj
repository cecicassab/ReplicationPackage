(ns protein-translation)

(defn translate-rna
  "Translates an RNA string into amino acids."
  [rna]
  (let [codon->amino {\AUG \M
                    \UUU \F \UUC \F
                    \UUA \L \UUG \L
                    \UCU \S \UCC \S \UCA \S \UCG \S
                    \UAU \Y \UAC \Y
                    \UGU \C \UGC \C
                    \UGG \W
                    \UAA \STOP \UAG \STOP \UGA \STOP}
        groups (partition 3 1 rna)
        protein (map #(get codon->amino (apply str %)) groups)]
    (take-while #(not= \STOP %) protein)))