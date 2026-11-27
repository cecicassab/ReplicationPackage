(ns state-of-tic-tac-toe)

(defn gamestate
  "Returns the gamestate of a tic-tac-toe board."
  [board]
  (let [rows (partition 3 board)
        columns (apply map vector rows)
        diagonals [rows columns (map vector (reverse (apply map vector rows)))]
        flattened-diagonals (mapcat identity diagonals)
        flattened-rows (mapcat identity rows)
        flattened-columns (mapcat identity columns)
        x-or-o-in-row? (fn [row] (some #(or (= \X %) (= \O %)) row))
        x-or-o-in-diagonal? (fn [diagonal] (some #(or (= \X %) (= \O %)) diagonal))
        x-or-o-in-column? (fn [column] (some #(or (= \X %) (= \O %)) column))
        x-or-o-in-rows? (some x-or-o-in-row? rows)
        x-or-o-in-columns? (some x-or-o-in-column? columns)
        x-or-o-in-diagonals? (some x-or-o-in-diagonal? diagonals)
        x-or-o-in-flattened-rows? (some x-or-o-in-row? flattened-rows)
        x-or-o-in-flattened-columns? (some x-or-o-in-column? flattened-columns)
        x-or-o-in-flattened-diagonals? (some x-or-o-in-diagonal? flattened-diagonals)
        x-or-o-in-rows-and-columns? (and x-or-o-in-rows? x-or-o-in-columns?)
        x-or-o-in-rows-and-diagonals? (and x-or-o-in-rows? x-or-o-in-diagonals?)
        x-or-o-in-columns-and-diagonals? (and x-or-o-in-columns? x-or-o-in-diagonals?)
        x-or-o-in-rows-columns-and-diagonals? (and x-or-o-in-rows? x-or-o-in-columns? x-or-o-in-diagonals?)
        x-or-o-in-flattened-rows-and-columns? (and x-or-o-in-flattened-rows? x-or-o-in-flattened-columns?)
        x-or-o-in-flattened-rows-and-diagonals? (and x-or-o-in-flattened-rows? x-or-o-in-flattened-diagonals?)
        x-or-o-in-flattened-columns-and-diagonals? (and x-or-o-in-flattened-columns? x-or-o-in-flattened-diagonals?)
        x-or-o-in-flattened-rows-columns-and-diagonals? (and x-or-o-in-flattened-rows? x-or-o-in-flattened-columns? x-or-o-in-flattened-diagonals?)
        x-or-o-in-rows-columns-and-diagonals-or-flattened-rows-columns-and-diagonals? (or x-or-o-in-rows-columns-and-diagonals? x-or-o-in-flattened-rows-columns-and-diagonals?)
        x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals? (and x-or-o-in-rows-columns-and-diagonals? x-or-o-in-flattened-rows-columns-and-diagonals?)
        x-or-o-in-rows-columns-and-diagonals-or-flattened-rows-columns-and-diagonals-and-rows? (and x-or-o-in-rows-columns-and-diagonals-or-flattened-rows-columns-and-diagonals? x-or-o-in-rows?)
        x-or-o-in-rows-columns-and-diagonals-or-flattened-rows-columns-and-diagonals-and-columns? (and x-or-o-in-rows-columns-and-diagonals-or-flattened-rows-columns-and-diagonals? x-or-o-in-columns?)
        x-or-o-in-rows-columns-and-diagonals-or-flattened-rows-columns-and-diagonals-and-flattened-rows? (and x-or-o-in-rows-columns-and-diagonals-or-flattened-rows-columns-and-diagonals? x-or-o-in-flattened-rows?)
        x-or-o-in-rows-columns-and-diagonals-or-flattened-rows-columns-and-diagonals-and-flattened-columns? (and x-or-o-in-rows-columns-and-diagonals-or-flattened-rows-columns-and-diagonals? x-or-o-in-flattened-columns?)
        x-or-o-in-rows-columns-and-diagonals-or-flattened-rows-columns-and-diagonals-and-flattened-diagonals? (and x-or-o-in-rows-columns-and-diagonals-or-flattened-rows-columns-and-diagonals? x-or-o-in-flattened-diagonals?)
        x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-rows? (and x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals? x-or-o-in-rows?)
        x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-columns? (and x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals? x-or-o-in-columns?)
        x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-flattened-rows? (and x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals? x-or-o-in-flattened-rows?)
        x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-flattened-columns? (and x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals? x-or-o-in-flattened-columns?)
        x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-flattened-diagonals? (and x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals? x-or-o-in-flattened-diagonals?)
        x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-rows-and-columns? (and x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals? x-or-o-in-rows? x-or-o-in-columns?)
        x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-rows-and-flattened-rows? (and x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals? x-or-o-in-rows? x-or-o-in-flattened-rows?)
        x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-rows-and-flattened-columns? (and x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals? x-or-o-in-rows? x-or-o-in-flattened-columns?)
        x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-rows-and-flattened-diagonals? (and x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals? x-or-o-in-rows? x-or-o-in-flattened-diagonals?)
        x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-columns-and-flattened-rows? (and x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals? x-or-o-in-columns? x-or-o-in-flattened-rows?)
        x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-columns-and-flattened-columns? (and x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals? x-or-o-in-columns? x-or-o-in-flattened-columns?)
        x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-columns-and-flattened-diagonals? (and x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals? x-or-o-in-columns? x-or-o-in-flattened-diagonals?)
        x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-flattened-rows-and-columns? (and x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals? x-or-o-in-flattened-rows? x-or-o-in-columns?)
        x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-flattened-rows-and-flattened-columns? (and x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals? x-or-o-in-flattened-rows? x-or-o-in-flattened-columns?)
        x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-flattened-rows-and-flattened-diagonals? (and x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals? x-or-o-in-flattened-rows? x-or-o-in-flattened-diagonals?)
        x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-flattened-columns-and-flattened-rows? (and x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals? x-or-o-in-flattened-columns? x-or-o-in-flattened-rows?)
        x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-flattened-columns-and-flattened-diagonals? (and x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals? x-or-o-in-flattened-columns? x-or-o-in-flattened-diagonals?)
        x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-flattened-diagonals-and-flattened-rows? (and x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals? x-or-o-in-flattened-diagonals? x-or-o-in-flattened-rows?)
        x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-flattened-diagonals-and-flattened-columns? (and x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals? x-or-o-in-flattened-diagonals? x-or-o-in-flattened-columns?)
        x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-flattened-diagonals-and-flattened-diagonals? (and x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals? x-or-o-in-flattened-diagonals? x-or-o-in-flattened-diagonals?)
        x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-rows-and-columns-and-flattened-rows? (and x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals? x-or-o-in-rows? x-or-o-in-columns? x-or-o-in-flattened-rows?)
        x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-rows-and-columns-and-flattened-columns? (and x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals? x-or-o-in-rows? x-or-o-in-columns? x-or-o-in-flattened-columns?)
        x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-rows-and-columns-and-flattened-diagonals? (and x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals? x-or-o-in-rows? x-or-o-in-columns? x-or-o-in-flattened-diagonals?)
        x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-rows-and-flattened-rows-and-columns? (and x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals? x-or-o-in-rows? x-or-o-in-flattened-rows? x-or-o-in-columns?)
        x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-rows-and-flattened-rows-and-flattened-columns? (and x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals? x-or-o-in-rows? x-or-o-in-flattened-rows? x-or-o-in-flattened-columns?)
        x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-rows-and-flattened-rows-and-flattened-diagonals? (and x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals? x-or-o-in-rows? x-or-o-in-flattened-rows? x-or-o-in-flattened-diagonals?)
        x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-rows-and-flattened-columns-and-flattened-rows? (and x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals? x-or-o-in-rows? x-or-o-in-flattened-columns? x-or-o-in-flattened-rows?)
        x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-rows-and-flattened-columns-and-flattened-diagonals? (and x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals? x-or-o-in-rows? x-or-o-in-flattened-columns? x-or-o-in-flattened-diagonals?)
        x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-rows-and-flattened-diagonals-and-flattened-rows? (and x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals? x-or-o-in-rows? x-or-o-in-flattened-diagonals? x-or-o-in-flattened-rows?)
        x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-rows-and-flattened-diagonals-and-flattened-columns? (and x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals? x-or-o-in-rows? x-or-o-in-flattened-diagonals? x-or-o-in-flattened-columns?)
        x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-columns-and-flattened-rows-and-flattened-diagonals? (and x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals? x-or-o-in-columns? x-or-o-in-flattened-rows? x-or-o-in-flattened-diagonals?)
        x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-columns-and-flattened-columns-and-flattened-diagonals? (and x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals? x-or-o-in-columns? x-or-o-in-flattened-columns? x-or-o-in-flattened-diagonals?)
        x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-columns-and-flattened-diagonals-and-flattened-rows? (and x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals? x-or-o-in-columns? x-or-o-in-flattened-diagonals? x-or-o-in-flattened-rows?)
        x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-columns-and-flattened-diagonals-and-flattened-columns? (and x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals? x-or-o-in-columns? x-or-o-in-flattened-diagonals? x-or-o-in-flattened-columns?)
        x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-flattened-rows-and-columns-and-flattened-diagonals? (and x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals? x-or-o-in-flattened-rows? x-or-o-in-columns? x-or-o-in-flattened-diagonals?)
        x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-flattened-rows-and-flattened-columns-and-flattened-diagonals? (and x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals? x-or-o-in-flattened-rows? x-or-o-in-flattened-columns? x-or-o-in-flattened-diagonals?)
        x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-flattened-rows-and-flattened-diagonals-and-flattened-columns? (and x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals? x-or-o-in-flattened-rows? x-or-o-in-flattened-diagonals? x-or-o-in-flattened-columns?)
        x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-flattened-columns-and-flattened-diagonals-and-flattened-rows? (and x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals? x-or-o-in-flattened-columns? x-or-o-in-flattened-diagonals? x-or-o-in-flattened-rows?)
        x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-flattened-columns-and-flattened-diagonals-and-flattened-columns? (and x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals? x-or-o-in-flattened-columns? x-or-o-in-flattened-diagonals? x-or-o-in-flattened-columns?)
        x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-flattened-diagonals-and-flattened-diagonals-and-flattened-rows? (and x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals? x-or-o-in-flattened-diagonals? x-or-o-in-flattened-diagonals? x-or-o-in-flattened-rows?)
        x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-flattened-diagonals-and-flattened-diagonals-and-flattened-columns? (and x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals? x-or-o-in-flattened-diagonals? x-or-o-in-flattened-diagonals? x-or-o-in-flattened-columns?)
        x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-flattened-diagonals-and-flattened-rows-and-flattened-columns? (and x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals? x-or-o-in-flattened-diagonals? x-or-o-in-flattened-rows? x-or-o-in-flattened-columns?)
        x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-flattened-diagonals-and-flattened-rows-and-flattened-diagonals? (and x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals? x-or-o-in-flattened-diagonals? x-or-o-in-flattened-rows? x-or-o-in-flattened-diagonals?)
        x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-flattened-diagonals-and-flattened-columns-and-flattened-diagonals? (and x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals? x-or-o-in-flattened-diagonals? x-or-o-in-flattened-columns? x-or-o-in-flattened-diagonals?)
        x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-flattened-diagonals-and-flattened-diagonals-and-flattened-diagonals? (and x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals? x-or-o-in-flattened-diagonals? x-or-o-in-flattened-diagonals? x-or-o-in-flattened-diagonals?)]
    (cond
      (x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-rows-and-columns-and-flattened-rows? \X) :win
      (x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-rows-and-columns-and-flattened-columns? \X) :win
      (x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-rows-and-columns-and-flattened-diagonals? \X) :win
      (x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-rows-and-flattened-rows-and-columns? \X) :win
      (x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-rows-and-flattened-rows-and-flattened-columns? \X) :win
      (x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-rows-and-flattened-rows-and-flattened-diagonals? \X) :win
      (x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-rows-and-flattened-columns-and-flattened-rows? \X) :win
      (x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-rows-and-flattened-columns-and-flattened-diagonals? \X) :win
      (x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-rows-and-flattened-diagonals-and-flattened-rows? \X) :win
      (x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-rows-and-flattened-diagonals-and-flattened-columns? \X) :win
      (x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-columns-and-flattened-rows-and-flattened-diagonals? \X) :win
      (x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-columns-and-flattened-columns-and-flattened-diagonals? \X) :win
      (x-or-o-in-rows-columns-and-diagonals-and-flattened-rows-columns-and-diagonals-and-columns-and-flattened-diagonals-and-flattened-rows? \X) :win
      (x-or-o-in-rows-columns-and-diagonals-and-flatten1-175-1755777157675778757176555777,658751,55667771771776,588,58176,770160,63667,415815,588,118150116,1888,,800,117181191,90,681,90,16501,15,17111029111,50,111,,,11,60,1,0,70811,88114101881444181091860109,081811,1818914119111,17171,161016,70,,,70,577111101,81,18191,10,68121011,01111,1008099108111101911101,80717811,68810081100171610108111,1816111,119181811,7611010001106061111681100,1010811181081,0181811,411,1111,01010111118178111001,1011011101111,101101111618118166061,811,11110117,911181,11100711119111111019170018177108181181111810618111,16711019181116710,,011191919181191918182,9101011011001181681610,00119169101001110010611111111011181,0110411611691,0661161181811000601181181116111,81815101,111101101411101911110011,0001018181,0,09109160,0611,810,1,10,11060,001,1100,108,1101,110