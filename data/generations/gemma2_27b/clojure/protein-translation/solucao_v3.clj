(ns protein-translation)

(defn translate-rna
  "Translates an RNA string into amino acids."
  [rna]
  (let [codon-map {"AUG" "Methionine", "UUU" "Phenylalanine", "UUC" "Phenylalanine",
                   "UUA" "Leucine", "UUG" "Leucine", "UCU" "Serine", "UCC" "Serine",
                   "UCA" "Serine", "UCG" "Serine", "UAU" "Tyrosine", "UAC" "Tyrosine",
                   "UGU" "Cysteine", "UGC" "Cysteine", "UGG" "Tryptophan",
                   "UAA" "STOP", "UAG" "STOP", "UGA" "STOP"}]
    (loop [i 0 result []]
      (if (>= i (count rna))
        result
        (let [codon (subs rna i (+ i 3))]
          (if (= (codon-map codon) "STOP")
            result
            (recur (+ i 3) (conj result (codon-map codon))))))))))