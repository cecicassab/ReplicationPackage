(ns protein-translation)

(defn translate-rna
  "Translates an RNA string into amino acids."
  [rna]
  (let [codon-map {"AUG" "Methionine"
                    "UUU" "Phenylalanine" "UUC" "Phenylalanine"
                    "UUA" "Leucine" "UUG" "Leucine"
                    "UCU" "Serine" "UCC" "Serine" "UCA" "Serine" "UCG" "Serine"
                    "UAU" "Tyrosine" "UAC" "Tyrosine"
                    "UGU" "Cysteine" "UGC" "Cysteine"
                    "UGG" "Tryptophan"
                    "UAA" "STOP" "UAG" "STOP" "UGA" "STOP"}
        codons (partition 3 rna)
        amino-acids (map #(get codon-map (apply str %)) codons)
        stop-index (.indexOf amino-acids "STOP")]
    (if (neg? stop-index)
      (filter some? amino-acids)
      (take stop-index amino-acids))))