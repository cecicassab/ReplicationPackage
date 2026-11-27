(ns protein-translation)

(defn translate-rna
  "Translates an RNA string into amino acids."
  [rna]
  (let [codon-map {"AUG" "Methionine",
                   "UUU" "Phenylalanine",
                   "UUC" "Phenylalanine",
                   "UUA" "Leucine",
                   "UUG" "Leucine",
                   "UCU" "Serine",
                   "UCC" "Serine",
                   "UCA" "Serine",
                   "UCG" "Serine",
                   "UAU" "Tyrosine",
                   "UAC" "Tyrosine",
                   "UGU" "Cysteine",
                   "UGC" "Cysteine",
                   "UGG" "Tryptophan",
                   "UAA" "STOP",
                   "UAG" "STOP",
                   "UGA" "STOP"}
        codons (->> (range 0 (count rna) 3)
                    (map (fn [i] (subs rna i (+ i 3))))
                    (filter (fn [c] (= 3 (count c)))))]
    (loop [codons codons, result []]
      (if (empty? codons)
        result
        (let [current-codon (first codons)
              amino-acid (get codon-map current-codon)]
          (if (nil? amino-acid)
            (recur (rest codons) result)
            (if (= amino-acid "STOP")
              result
              (recur (rest codons) (conj result amino-acid)))))))))