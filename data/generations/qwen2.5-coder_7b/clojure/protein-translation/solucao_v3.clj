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
        translated (map (fn [codon] (codon-map codon)) codons)]
    (take-while #(not= "STOP" %) translated)))