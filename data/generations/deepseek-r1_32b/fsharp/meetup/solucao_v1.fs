module Meetup

open System

type Week = First | Second | Third | Fourth | Last | Teenth

let meetup year month week dayOfWeek: DateTime =
    if week = Teenth then
        let foundDay = 
            [13..19]
            |> List.tryFind (fun day -> 
                let date = DateTime(year, month, day)
                date.DayOfWeek = dayOfWeek)
        match foundDay with
        | Some day -> DateTime(year, month, day)
        | None -> failwith "No date found"
    else
        let allDates =
            [1..DateTime.DaysInMonth(year, month)]
            |> List.map (fun day -> DateTime(year, month, day))
            |> List.filter (fun d -> d.DayOfWeek = dayOfWeek)
        match week with
        | First -> allDates.[0]
        | Second -> allDates.[1]
        | Third -> allDates.[2]
        | Fourth -> allDates.[3]
        | Last -> allDates.[allDates.Length - 1]
        | Teenth -> failwith "This case is handled earlier"