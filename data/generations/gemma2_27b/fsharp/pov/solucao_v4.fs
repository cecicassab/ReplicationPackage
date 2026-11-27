module Pov =

    type Node = { Id: int; Children: Node list }

    let rec reparent (tree: Node) (targetId: int) =
        let rec findNode node =
            if node.Id = targetId then Some node
            else
                node.Children
                |> List.collect (fun child -> findNode child)
                |> List.tryHead

        match findNode tree with
        | Some targetNode ->
            let rec buildPath parent target =
                match parent with
                | None -> target
                | Some p -> { Id = target.Id; Children = [ buildPath (Some target) (p) ] }
            buildPath None targetNode
        | None -> failwithf "Target node with ID %d not found" targetId