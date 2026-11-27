module Connect

open System

type Player = O | X

type Board = Player option array array

let isWinner board player =
    let rows = Array.length board
    let cols = Array.length board.[0]

    let rec checkRow row col =
        if row < 0 || row >= rows || col < 0 || col >= cols then
            false
        elif board.[row].[col] <> Some player then
            false
        else
            board.[row].[col] <- None
            checkRow (row - 1) col ||
            checkRow (row + 1) col ||
            checkRow row (col - 1) ||
            checkRow row (col + 1) ||
            checkRow (row - 1) (col - 1) ||
            checkRow (row - 1) (col + 1)

    let rec checkCol row col =
        if row < 0 || row >= rows || col < 0 || col >= cols then
            false
        elif board.[row].[col] <> Some player then
            false
        else
            board.[row].[col] <- None
            checkCol row (col - 1) ||
            checkCol row (col + 1) ||
            checkCol (row - 1) col ||
            checkCol (row + 1) col ||
            checkCol (row - 1) (col - 1) ||
            checkCol (row + 1) (col + 1)

    for i in 0 .. rows - 1 do
        if checkRow i 0 then
            true
        elif checkRow i (cols - 1) then
            true

    for j in 0 .. cols - 1 do
        if checkCol 0 j then
            true
        elif checkCol (rows - 1) j then
            true

    false

let determineWinner board =
    if isWinner board O then
        Some O
    elif isWinner board X then
        Some X
    else
        None