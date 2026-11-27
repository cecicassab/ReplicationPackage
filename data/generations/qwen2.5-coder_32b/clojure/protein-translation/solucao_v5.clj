(ns protein-translation)

(defn translate-rna
  "Translates an RNA string into amino acids."
  [rna]
  (let [codon-to-amino-acid {"AUG" "Methionine"
                             "UUU" "Phenylalanine" "UUC" "Phenylalanine"
                             "UUA" "Leucine" "UUG" "Leucine"
                             "UCU" "Serine" "UCC" "Serine" "UCA" "Serine" "UCG" "Serine"
                             "UAU" "Tyrosine" "UAC" "Tyrosine"
                             "UGU" "Cysteine" "UGC" "Cysteine"
                             "UGG" "Tryptophan"
                             "UAA" "STOP" "UAG" "STOP" "UGA" "STOP"}
        codons (partition 3 rna)
        amino-acids (map #(get codon-to-amino-acid (apply str %)) codons)]
    (take-while #(not= % "STOP") amino-acids)))