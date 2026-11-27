module Meetup

open System

type Week = First | Second | Third | Fourth | Last | Teenth

let meetup year month week dayOfWeek: DateTime =
    let firstDay = DateTime(year, month, 1)
    let firstDayOfWeek = firstDay.DayOfWeek
    let offset =
        match week with
        | First -> 0
        | Second -> 7
        | Third -> 14
        | Fourth -> 21
        | Last -> (DateTime.DaysInMonth(year, month) - 7)
        | Teenth ->
            let targetDay =
                match dayOfWeek with
                | DayOfWeek.Monday -> 13
                | DayOfWeek.Tuesday -> 14
                | DayOfWeek.Wednesday -> 15
                | DayOfWeek.Thursday -> 16
                | DayOfWeek.Friday -> 17
                | DayOfWeek.Saturday -> 18
                | DayOfWeek.Sunday -> 19
                | _ -> failwith "Invalid day of week"
            let firstDayOfTeenth = firstDay.AddDays(7.0)
            if firstDayOfTeenth.Day = targetDay then 0
            else 7
    let targetDay = firstDay.AddDays(float offset)
    if targetDay.DayOfWeek <> dayOfWeek then
        let days =
            match week with
            | Teenth -> 10
            | _ -> 7
        let targetDay = targetDay.AddDays(float days)
        if targetDay.DayOfWeek <> dayOfWeek then
            failwith "No meetup found"
        else targetDay
    else targetDay