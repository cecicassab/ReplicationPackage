module GoCounting =

    let rec exploreTerritory board x y player =
        if x < 0 || y < 0 || x >= Array2D.length1 board || y >= Array2D.length2 board then
            []
        elif board.[x, y] <> 0 then
            []
        else
            board.[x, y] <- player
            [ (x, y) ] @ exploreTerritory board (x + 1) y player @
            exploreTerritory board (x - 1) y player @
            exploreTerritory board x (y + 1) player @
            exploreTerritory board x (y - 1) player

    let countTerritory board player =
        let mutable territory = []
        for x in 0 .. Array2D.length1 board - 1 do
            for y in 0 .. Array2D.length2 board - 1 do
                if board.[x, y] = 0 then
                    territory <- territory @ exploreTerritory board x y player
        territory |> Seq.length

    let territoryAt board x y =
        if x < 0 || y < 0 || x >= Array2D.length1 board || y >= Array2D.length2 board then
            None
        elif board.[x, y] = 0 then
            Some (exploreTerritory board x y 1)
        else
            None