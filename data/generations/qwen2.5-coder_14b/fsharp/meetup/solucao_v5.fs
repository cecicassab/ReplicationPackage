module Meetup

open System

type Week = First | Second | Third | Fourth | Last | Teenth

let meetup year month week dayOfWeek: DateTime =
    let daysInMonth = DateTime.DaysInMonth(year, month)
    let mutable date = DateTime(year, month, 1)
    let mutable count = 0

    while date.DayOfWeek <> dayOfWeek do
        date <- date.AddDays(1.0)

    match week with
    | First -> date
    | Second -> date.AddDays(7.0)
    | Third -> date.AddDays(14.0)
    | Fourth -> date.AddDays(21.0)
    | Last -> 
        while date.AddMonths(1).Day <> 1 do
            date <- date.AddDays(1.0)
        date
    | Teenth -> 
        while date.Day < 13 || date.Day > 19 do
            date <- date.AddDays(1.0)
        date