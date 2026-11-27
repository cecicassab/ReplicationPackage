module Pov =

    type TreeNode = { Value: int; Children: TreeNode list }

    let rec reparent (tree: TreeNode) (target: int) =
        let rec findNode node target =
            if node.Value = target then Some node
            else
                node.Children
                |> List.tryFind (fun child -> findNode child target)

        match findNode tree target with
        | Some targetNode ->
            { Value = target; Children = [ for child in tree.Children do
                                                if child.Value <> target then
                                                    yield! reparent child target ] }
        | None -> tree