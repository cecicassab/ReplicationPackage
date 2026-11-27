module Diamond

let make letter = 
    let c = Char.ToUpper letter
    let letterPos = int c - int 'A' + 1
    let size = 2 * letterPos - 1
    let middle_row = (size - 1) / 2
    let rows = 
        [ for i in 0..size-1 do
            let current_letter = 
                if i <= middle_row then
                    char (int 'A' + i)
                else
                    char (int 'A' + (size - 1 - i))
            let positions = 
                if i = 0 || i = size - 1 then
                    [middle_row]
                else
                    let distance = middle_row - i
                    [middle_row - distance; middle_row + distance]
            let arr = Array.create size ' '
            for pos in positions do
                arr.[pos] <- current_letter
            new string(arr) ]
    rows |> String.concat "\n"