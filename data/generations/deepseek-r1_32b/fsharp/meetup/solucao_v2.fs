module Meetup

open System

type Week = First | Second | Third | Fourth | Last | Teenth

let meetup year month week dayOfWeek: DateTime = 
    let lastDay = DateTime.DaysInMonth(year, month)
    let dates = 
        [ for day in 1..lastDay do
            let d = new DateTime(year, month, day)
            if d.DayOfWeek = dayOfWeek then yield d ]
    match week with
    | First -> dates.[0]
    | Second -> dates.[1]
    | Third -> dates.[2]
    | Fourth -> dates.[3]
    | Last -> dates.[dates.Length - 1]
    | Teenth -> 
        let candidates = dates |> List.filter (fun d -> d.Day >= 13 && d.Day <= 19)
        candidates.[0]