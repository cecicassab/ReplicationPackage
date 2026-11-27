module Meetup

open System
open System.Globalization

type Week = First | Second | Third | Fourth | Last | Teenth

let meetup year month week dayOfWeek: DateTime =
    let startDate = new DateTime(year, month, 1)
    let daysInMonth = DateTime.DaysInMonth(year, month)
    let mutable date = startDate

    while date.Day < 13 do
        if date.DayOfWeek = dayOfWeek then
            match week with
            | First -> return date
            | Second -> date <- date.AddDays(7)
            | Third -> date <- date.AddDays(14)
            | Fourth -> date <- date.AddDays(21)
            | Last -> date <- date.AddDays(28)
            | Teenth -> if date.Day >= 13 then return date
        date <- date.AddDays(1)

    if week = Last then
        date <- date.AddDays(7)
        while date.DayOfWeek <> dayOfWeek do
            date <- date.AddDays(1)
        return date
    else
        failwith "Week not found"