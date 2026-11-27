module Meetup

open System

type Week = First | Second | Third | Fourth | Last | Teenth

let meetup year month week dayOfWeek: DateTime =
    match week with
    | Teenth ->
        let possibleDays = [13..19]
        let matching = possibleDays
                        |> List.map (fun d -> DateTime(year, month, d))
                        |> List.filter (fun dt -> dt.DayOfWeek = dayOfWeek)
        matching.[0]
    | _ ->
        let daysInMonth = DateTime.DaysInMonth(year, month)
        let dates = [1..daysInMonth] |> List.map (fun d -> DateTime(year, month, d))
        let filtered = dates |> List.filter (fun dt -> dt.DayOfWeek = dayOfWeek)
        match week with
        | First -> filtered.[0]
        | Second -> filtered.[1]
        | Third -> filtered.[2]
        | Fourth -> filtered.[3]
        | Last -> filtered.[filtered.Length - 1]
        | _ -> failwith "Invalid week"