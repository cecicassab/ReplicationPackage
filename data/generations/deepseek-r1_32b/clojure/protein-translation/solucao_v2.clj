(ns protein-translation)

(defn translate-rna
  "Translates an RNA string into amino acids."
  [rna]
  (let [codon-to-amino {"AUG" "Methionine"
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
                        "UGA" "STOP"}
        max-i (- (count rna) 3)
        codons (if (neg? max-i)
                 []
                 (map (fn [i] (subs rna i (+ i 3))) (range 0 (max 0 max-i) 3)))]
    (loop [codons codons
           protein []]
      (if (empty? codons)
        protein
        (let [current-codon (first codons)
              amino (get codon-to-amino current-codon)]
          (if (= amino "STOP")
            protein
            (if amino
              (recur (rest codons) (conj protein amino))
              (recur (rest codons) protein))))))))