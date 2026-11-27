(ns protein-translation)

(defn translate-rna
  "Translates an RNA string into amino acids."
  [rna]
  (let [codon-map {"AUG" "Methionine", "UUU" "Phenylalanine", "UUC" "Phenylalanine",
                   "UUA" "Leucine", "UUG" "Leucine", "UCU" "Serine", "UCC" "Serine",
                   "UCA" "Serine", "UCG" "Serine", "UAU" "Tyrosine", "UAC" "Tyrosine",
                   "UGU" "Cysteine", "UGC" "Cysteine", "UGG" "Tryptophan",
                   "UAA" "STOP", "UAG" "STOP", "UGA" "STOP"}
        codons (partition 3 rna)]
    (loop [amino-acids [] codon-seq codons]
      (if (empty? codon-seq)
        amino-acids
        (let [codon (apply str codon-seq)]
          (if (= (codon-map codon) "STOP")
            amino-acids
            (recur (conj amino-acids (codon-map codon)) (rest codon-seq)))))))