module GoCounting =

    type Point = { X: int; Y: int }

    let rec exploreTerritory (board: 'a[,]) (point: Point) (player: 'a) =
        if point.X < 0 || point.X >= board.GetLength(0) || point.Y < 0 || point.Y >= board.GetLength(1) then
            []
        elif board.[point.X, point.Y] <> player && board.[point.X, point.Y] <> 0 then
            []
        elif board.[point.X, point.Y] = 1 then
            [point] @ exploreTerritory board { point with X = point.X + 1 } player @
            exploreTerritory board { point with X = point.X - 1 } player @
            exploreTerritory board { point with Y = point.Y + 1 } player @
            exploreTerritory board { point with Y = point.Y - 1 } player
        else
            []

    let countTerritory (board: 'a[,]) (player: 'a) =
        let mutable territory = []
        for x in 0 .. board.GetLength(0) - 1 do
            for y in 0 .. board.GetLength(1) - 1 do
                if board.[x, y] = player then
                    territory <- territory @ exploreTerritory board { X = x; Y = y } player
        territory |> Seq.distinct |> Seq.length

    let getTerritory (board: 'a[,]) (point: Point) =
        if point.X < 0 || point.X >= board.GetLength(0) || point.Y < 0 || point.Y >= board.GetLength(1) then
            None
        elif board.[point.X, point.Y] <> 0 then
            Some (exploreTerritory board point board.[point.X, point.Y])
        else
            None