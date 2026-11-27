let transpose input =
    let rows = input.Split('\n')
    let maxWidth = rows |> Seq.maxBy (fun row -> row.Length) |> String.length
    let paddedRows = rows |> Seq.map (fun row -> row.PadLeft(maxWidth, ' '))
    let transposed = 
        paddedRows
        |> Seq.map (fun row -> row.ToCharArray())
        |> Seq.transpose
        |> Seq.map (fun col -> col |> Array.map string |> String.concat "")
    String.concat "\n" transposed