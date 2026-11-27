module Pov =

    type Node = { Value: int; Children: Node list }

    let rec reparent (tree: Node) (target: int) =
        let rec findNode node target =
            if node.Value = target then Some node
            else
                node.Children
                |> List.tryFind (fun child -> findNode child target)

        match findNode tree target with
        | Some targetNode ->
            let rec buildTree parent targetNode =
                { Value = targetNode.Value; Children = targetNode.Children |> List.map (fun child -> buildTree targetNode child) }
            buildTree null targetNode
        | None -> tree