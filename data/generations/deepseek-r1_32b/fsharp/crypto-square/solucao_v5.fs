module CryptoSquare

open System

let ciphertext input = 
    // Normalize the input: remove non-letters and convert to lowercase
    let normalized = 
        input
        |> Seq.filter (fun c -> Char.IsLetter c)
        |> Seq.map Char.ToLower
        |> Seq.toArray
        |> string
    let len = normalized.Length
    if len = 0 then
        ""
    else
        // Determine the grid dimensions r and c
        let r = int (Math.Sqrt(float len))
        let (r, c) =
            if r * r >= len then (r, r)
            elif r * (r + 1) >= len then (r, r + 1)
            else (r + 1, r + 1)
        // Pad the normalized string to make its length r * c
        let totalLength = r * c
        let padded = normalized.PadRight(totalLength, ' ')
        // Create the grid
        let grid = 
            [0..r-1]
            |> List.map (fun i -> 
                let start = i * c
                padded.Substring(start, c)
            )
        // Read the grid column-wise to form the cipher text
        let cipher = 
            [0..c-1]
            |> List.collect (fun j -> 
                [0..r-1]
                |> List.map (fun i -> grid.[i].[j])
            )
            |> List.fold (fun s c -> s + string c) ""
        // Split the cipher into c chunks of r characters each
        let chunks = 
            cipher
            |> Seq.chunkBySize r
            |> Seq.map (fun chunk -> new string(chunk))
            |> Seq.toList
        // Join the chunks with spaces
        String.Join(" ", chunks)