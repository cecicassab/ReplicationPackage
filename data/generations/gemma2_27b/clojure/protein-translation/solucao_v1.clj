(ns protein-translation)

(defn translate-rna
  "Translates an RNA string into amino acids."
  [rna]
  (loop [codons (partition 3 rna)
         protein []]
    (if (empty? codons)
      protein
      (let [codon (apply str codons)]
        (cond
          (= codon "UAA") protein
          (= codon "UAG") protein
          (= codon "UGA") protein
          (= codon "AUG") (recur (rest codons) (conj protein "Methionine"))
          (contains? #{"UUU" "UUC"} codon) (recur (rest codons) (conj protein "Phenylalanine"))
          (contains? #{"UUA" "UUG"} codon) (recur (rest codons) (conj protein "Leucine"))
          (contains? #{"UCU" "UCC" "UCA" "UCG"} codon) (recur (rest codons) (conj protein "Serine"))
          (contains? #{"UAU" "UAC"} codon) (recur (rest codons) (conj protein "Tyrosine"))
          (contains? #{"UGU" "UGC"} codon) (recur (rest codons) (conj protein "Cysteine"))
          (= codon "UGG") (recur (rest codons) (conj protein "Tryptophan"))
          :else (recur (rest codons) protein))))))