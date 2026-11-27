module Meetup

open System

type Week = First | Second | Third | Fourth | Last | Teenth

let meetup year month week dayOfWeek: DateTime =
    let firstDay = DateTime(year, month, 1)
    let offset = 
        match week with
        | First -> 0
        | Second -> 7
        | Third -> 14
        | Fourth -> 21
        | Last -> (DateTime.DaysInMonth(year, month) - 7)
        | Teenth -> 13
    let targetDay = firstDay.AddDays(float offset)
    let adjust = 
        if targetDay.DayOfWeek = dayOfWeek then targetDay
        else targetDay.AddDays(7.0)
    if adjust.Month <> month then
        failwith "Teenth not in that month"
    else adjust