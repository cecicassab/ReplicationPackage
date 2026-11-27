module ResistorColorTrio

let label colors =
    let colorValues = [|"black"; "brown"; "red"; "orange"; "yellow"; "green"; "blue"; "violet"; "grey"; "white"|]
    let firstColorValue = Array.findIndex (fun c -> c = colors.[0]) colorValues
    let secondColorValue = Array.findIndex (fun c -> c = colors.[1]) colorValues
    let mainValue = firstColorValue * 10 + secondColorValue
    let exponent = Array.findIndex (fun c -> c = colors.[2]) colorValues
    let resistance = mainValue * (10 ** exponent)

    if resistance >= 1000 then
        sprintf "%d kiloohms" (resistance / 1000)
    else
        sprintf "%d ohms" resistance