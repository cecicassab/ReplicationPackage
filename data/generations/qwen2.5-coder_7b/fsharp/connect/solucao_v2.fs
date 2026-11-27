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
            checkRow (row + 1) (col + 1)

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

    let rec checkDiag1 row col =
        if row < 0 || row >= rows || col < 0 || col >= cols then
            false
        elif board.[row].[col] <> Some player then
            false
        else
            board.[row].[col] <- None
            checkDiag1 (row - 1) (col - 1) ||
            checkDiag1 (row + 1) (col + 1) ||
            checkDiag1 row (col - 1) ||
            checkDiag1 row (col + 1) ||
            checkDiag1 (row - 1) col ||
            checkDiag1 (row + 1) col

    let rec checkDiag2 row col =
        if row < 0 || row >= rows || col < 0 || col >= cols then
            false
        elif board.[row].[col] <> Some player then
            false
        else
            board.[row].[col] <- None
            checkDiag2 (row - 1) (col + 1) ||
            checkDiag2 (row + 1) (col - 1) ||
            checkDiag2 row (col - 1) ||
            checkDiag2 row (col + 1) ||
            checkDiag2 (row - 1) col ||
            checkDiag2 (row + 1) col

    for i in 0 .. rows - 1 do
        if checkRow i 0 then
            true

    for i in 0 .. cols - 1 do
        if checkCol 0 i then
            true

    if checkDiag1 0 0 then
        true

    if checkDiag2 0 (cols - 1) then
        true

    false

let determineWinner board =
    if isWinner board O then
        Some O
    elif isWinner board X then
        Some X
    else
        None