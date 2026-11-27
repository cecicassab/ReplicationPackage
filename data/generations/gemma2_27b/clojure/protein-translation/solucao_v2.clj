(ns protein-translation)

(defn translate-rna
  "Translates an RNA string into amino acids."
  [rna]
  (loop [codons (partition 3 rna)
         protein []]
    (if (empty? codons)
      protein
      (let [codon (first codons)
            amino-acid (case codon
                         "AUG" "Methionine"
                         "UUU" "Phenylalanine"
                         "UUC" "Phenylalanine"
                         "UUA" "Leucine"
                         "UUG" "Leucine"
                         "UCU" "Serine"
                         "UCC" "Serine"
                         "UCA" "Serine"
                         "UCG" "Serine"
                         "UAU" "Tyrosine"
                         "UAC" "Tyrosine"
                         "UGU" "Cysteine"
                         "UGC" "Cysteine"
                         "UGG" "Tryptophan"
                         "UAA" "STOP"
                         "UAG" "STOP"
                         "UGA" "STOP"
                         nil)]
        (if (= amino-acid "STOP")
          protein
          (recur (rest codons) (conj protein amino-acid)))))))