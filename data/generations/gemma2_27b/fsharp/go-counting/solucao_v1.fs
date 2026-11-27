module GoCounting =
    let rec exploreTerritory board x y player =
        if x < 0 || y < 0 || x >= board.Length || y >= board.[0].Length then
            []
        elif board.[x].[y] <> 0 then
            if board.[x].[y] = player then
                [ (x, y) ]
            else
                []
        else
            let mutable territory = [ (x, y) ]
            board.[x].[y] <- player // Mark as visited
            territory <- territory @ exploreTerritory board (x + 1) y player
            territory <- territory @ exploreTerritory board (x - 1) y player
            territory <- territory @ exploreTerritory board x (y + 1) player
            territory <- territory @ exploreTerritory board x (y - 1) player
            territory

    let countTerritory board player =
        let mutable territory = []
        for x in 0 .. board.Length - 1 do
            for y in 0 .. board.[0].Length - 1 do
                if board.[x].[y] = 0 then
                    territory <- territory @ exploreTerritory board x y player
        territory |> Seq.length

    let getTerritoryAt board x y =
        if x < 0 || y < 0 || x >= board.Length || y >= board.[0].Length then
            None
        elif board.[x].[y] <> 0 then
            Some board.[x].[y]
        else
            let territory = exploreTerritory board x y 1
            if List.contains (x, y) territory then
                Some 1
            else
                let territory = exploreTerritory board x y 2
                if List.contains (x, y) territory then
                    Some 2
                else
                    None