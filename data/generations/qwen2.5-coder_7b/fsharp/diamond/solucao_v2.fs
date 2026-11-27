module Diamond

let make letter =
    let rows = 
        seq {
            for i in 0 .. int letter - int 'A' do
                yield (String.replicate (int letter - i - 1) ' ' + string (char (int 'A' + i)) + String.replicate (2 * i) ' ' + string (char (int 'A' + i)) + String.replicate (int letter - i - 1) ' ')
            for i in int letter - 2 .. -1 .. 0 do
                yield (String.replicate (int letter - i - 1) ' ' + string (char (int 'A' + i)) + String.replicate (2 * i) ' ' + string (char (int 'A' + i)) + String.replicate (int letter - i - 1) ' ')
        }
    rows |> Seq.toArray