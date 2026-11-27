module Connect

type Player = O | X

type Board = Board of string list

let winner (board: Board) : Player option = failwith "TODO"