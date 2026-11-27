module Meetup

open System

type Week = First | Second | Third | Fourth | Last | Teenth

let meetup year month week dayOfWeek: DateTime =
    let daysInMonth = DateTime.DaysInMonth(year, month)
    let mutable date = DateTime(year, month, 1)
    let mutable count = 0

    while date.Month = month do
        if date.DayOfWeek = dayOfWeek then
            count <- count + 1
            match week with
            | First when count = 1 -> date <- date
            | Second when count = 2 -> date <- date
            | Third when count = 3 -> date <- date
            | Fourth when count = 4 -> date <- date
            | Last when count = 1 && date.Day > daysInMonth - 7 -> date <- date
            | Teenth when date.Day >= 13 && date.Day <= 19 -> date <- date
            | _ -> ()
        date <- date.AddDays(1.0)

    date