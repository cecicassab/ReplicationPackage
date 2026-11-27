module Pov =

    type Node = { Value: int; Children: Node list }

    let rec reparent tree target =
        let rec findPath node target =
            if node.Value = target then
                [node]
            else
                List.collect (fun child -> findPath child target) node.Children

        let pathToTarget = findPath tree target
        let newRoot = List.head pathToTarget

        let rec buildTreeFromPath path =
            match path with
            | [] -> None
            | [node] -> Some node
            | node :: rest ->
                let children = List.map (fun child ->
                    if child.Value <> node.Value then
                        { child with Children = List.filter (fun n -> n.Value <> node.Value) child.Children }
                    else
                        { child with Children = [] }
                ) node.Children
                Some { Value = node.Value; Children = children }

        buildTreeFromPath pathToTarget