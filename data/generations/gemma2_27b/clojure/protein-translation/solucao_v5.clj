(ns protein-translation)

(defn translate-rna
  "Translates an RNA string into amino acids."
  [rna]
  (loop [codons (partition 3 rna)
         protein []]
    (if (empty? codons)
      protein
      (let [codon (apply str codons)]
        (case codon
          "AUG" (recur (rest codons) (conj protein "Methionine"))
          "UUU" (recur (rest codons) (conj protein "Phenylalanine"))
          "UUC" (recur (rest codons) (conj protein "Phenylalanine"))
          "UUA" (recur (rest codons) (conj protein "Leucine"))
          "UUG" (recur (rest codons) (conj protein "Leucine"))
          "UCU" (recur (rest codons) (conj protein "Serine"))
          "UCC" (recur (rest codons) (conj protein "Serine"))
          "UCA" (recur (rest codons) (conj protein "Serine"))
          "UCG" (recur (rest codons) (conj protein "Serine"))
          "UAU" (recur (rest codons) (conj protein "Tyrosine"))
          "UAC" (recur (rest codons) (conj protein "Tyrosine"))
          "UGU" (recur (rest codons) (conj protein "Cysteine"))
          "UGC" (recur (rest codons) (conj protein "Cysteine"))
          "UGG" (recur (rest codons) (conj protein "Tryptophan"))
          "UAA" protein
          "UAG" protein
          "UGA" protein
          (recur (rest codons) protein))))))