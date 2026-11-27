(ns protein-translation)

(defn translate-rna
  "Translates an RNA string into amino acids."
  [rna]
  (let [codon->aa {"AUG" "Methionine"
                   "UUU" "Phenylalanine" "UUC" "Phenylalanine"
                   "UUA" "Leucine" "UUG" "Leucine"
                   "UCU" "Serine" "UCC" "Serine" "UCA" "Serine" "UCG" "Serine"
                   "UAU" "Tyrosine" "UAC" "Tyrosine"
                   "UGU" "Cysteine" "UGC" "Cysteine"
                   "UGG" "Tryptophan"
                   "UAA" "STOP" "UAG" "STOP" "UGA" "STOP"}]
    (loop [rna rna
           aas []]
      (if (empty? rna)
        aas
        (let [codon (subs rna 0 3)
              aa (get codon->aa codon)]
          (if (= aa "STOP")
            aas
            (recur (subs rna 3) (conj aas aa))))))))