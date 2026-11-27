module GoCounting

open System.Collections.Generic

type Color = Black | White

let territory (board: string list) (coordinate: int * int) : Color option =
    let rows = board.Length
    if rows = 0 then
        None
    let cols = board[0].Length
    let processed = Array2D.create rows cols None
    let visited = Array2D.create rows cols false

    for i in 0..rows-1 do
        for j in 0..cols-1 do
            if not visited.[i,j] && board[i][j] = '.' then
                let queue = Queue()
                queue.Enqueue (i,j)
                visited.[i,j] <- true
                let mutable isOnEdge = false
                let region = [ (i,j) ]

                while queue.Count > 0 do
                    let (x,y) = queue.Dequeue()
                    if x = 0 || x = rows-1 || y = 0 || y = cols-1 then
                        isOnEdge <- true
                    for dx, dy in [ (-1,0); (1,0); (0,-1); (0,1) ] do
                        let nx = x + dx
                        let ny = y + dy
                        if nx >= 0 && nx < rows && ny >= 0 && ny < cols && not visited.[nx,ny] && board[nx][ny] = '.' then
                            visited.[nx,ny] <- true
                            queue.Enqueue (nx, ny)
                            region.Add (nx, ny)

                if isOnEdge then
                    for (x,y) in region do
                        processed.[x,y] <- None
                else
                    let mutable colors = Set.empty<Color>
                    for (x,y) in region do
                        for dx, dy in [ (-1,0); (1,0); (0,-1); (0,1) ] do
                            let nx = x + dx
                            let ny = y + dy
                            if nx >= 0 && nx < rows && ny >= 0 && ny < cols then
                                let c = board[nx][ny]
                                if c = 'O' then
                                    colors.Add Black
                                elif c = 'X' then
                                    colors.Add White

                    if colors.Count = 1 then
                        let color = colors |> Set.toList |> List.head
                        for (x,y) in region do
                            processed.[x,y] <- Some color
                    else
                        for (x,y) in region do
                            processed.[x,y] <- None

    let x, y = coordinate
    if x < 0 || x >= rows || y < 0 || y >= cols then
        None
    else
        processed.[x,y]