(ns protein-translation)

(defn translate-rna
  "Translates an RNA string into amino acids."
  [rna]
  (let [codon-map {"AUG" "Methionine"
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
                   "UAA" :stop
                   "UAG" :stop
                   "UGA" :stop}]
    (let [codons (loop [i 0, result []]
                   (if (>= i (count rna))
                     result
                     (let [end (+ i 3)]
                       (if (> end (count rna))
                         result
                         (recur end (conj result (subs rna i end)))))))]
      (loop [codons codons, protein []]
        (if (empty? codons)
          protein
          (let [current-codon (first codons)]
            (let [amino-acid (get codon-map current-codon)]
              (if (= amino-acid :stop)
                protein
                (recur (rest codons) (conj protein amino-acid)))))))))))