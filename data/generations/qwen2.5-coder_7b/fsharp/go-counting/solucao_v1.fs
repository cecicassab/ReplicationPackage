module GoCounting

type Point = int * int

type Board = Map<Point, char>

let rec isTerritory board player point visited =
    if Map.containsKey point visited then
        visited
    else
        let neighbors = [(0, 1); (1, 0); (0, -1); (-1, 0)]
        let mutable newVisited = Map.add point player visited
        let mutable allNeighborsVisited = true

        for (dx, dy) in neighbors do
            let neighbor = (fst point + dx, snd point + dy)
            if Map.containsKey neighbor board then
                match Map.find neighbor board with
                | 'O' when snd player = 'O' -> newVisited <- isTerritory board player neighbor newVisited
                | 'I' -> ()
                | _ -> allNeighborsVisited <- false
            else
                allNeighborsVisited <- false

        if allNeighborsVisited then
            newVisited
        else
            visited

let countTerritory board player =
    let mutable territory = Map.empty
    let mutable visited = Map.empty

    for point in Map.keys board do
        if not (Map.containsKey point visited) then
            territory <- Map.add point (isTerritory board player point visited) territory
            visited <- isTerritory board player point visited

    territory