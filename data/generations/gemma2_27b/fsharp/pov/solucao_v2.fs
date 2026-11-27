module Pov =

    type Node = { Id: int; Children: Node list }

    let rec reparent (tree: Node) (targetId: int) =
        let rec findNode node =
            if node.Id = targetId then node
            else
                match node.Children with
                | [] -> failwithf "Target node %i not found" targetId
                | children -> Seq.tryFind findNode children
        let targetNode = findNode tree
        let parent =
            match targetNode.Children with
            | [] -> None
            | children -> Some { Id = targetNode.Id; Children = children }
        { Id = targetId; Children = [yield! (match parent with Some p -> p.Children | None -> []) ] }