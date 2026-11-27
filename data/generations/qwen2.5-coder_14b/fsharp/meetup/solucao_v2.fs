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
            | First -> if count = 1 then return date
            | Second -> if count = 2 then return date
            | Third -> if count = 3 then return date
            | Fourth -> if count = 4 then return date
            | Last -> if date.Day + 7 > daysInMonth then return date
            | Teenth -> if date.Day >= 13 && date.Day <= 19 then return date
        date <- date.AddDays(1.0)

    failwith "Date not found"