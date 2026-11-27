module Meetup

open System
open System.Globalization

type Week = First | Second | Third | Fourth | Last | Teenth

let meetup year month week dayOfWeek: DateTime =
    let daysInMonth = DateTime.DaysInMonth(year, month)
    let startDate = new DateTime(year, month, 1)
    let firstDayOfWeek = startDate.DayOfWeek
    let offset = int dayOfWeek - int firstDayOfWeek
    let firstDayOfMonthIsTargetDay = offset >= 0

    let getDayOfWeek day =
        if day >= daysInMonth then
            None
        else
            let date = new DateTime(year, month, day)
            if date.DayOfWeek = dayOfWeek then
                Some date
            else
                None

    let rec findDayOfWeek day =
        match getDayOfWeek day with
        | Some date -> date
        | None -> findDayOfWeek (day + 1)

    let firstTargetDay =
        if firstDayOfMonthIsTargetDay then
            startDate.AddDays(offset)
        else
            startDate.AddDays(offset + 7)

    match week with
    | First -> firstTargetDay
    | Second -> firstTargetDay.AddDays(7)
    | Third -> firstTargetDay.AddDays(14)
    | Fourth -> firstTargetDay.AddDays(21)
    | Last ->
        let lastDayOfMonth = new DateTime(year, month, daysInMonth)
        let lastTargetDay = lastDayOfMonth.AddDays(-1)
        if lastTargetDay.DayOfWeek = dayOfWeek then
            lastTargetDay
        else
            lastTargetDay.AddDays(-(int lastTargetDay.DayOfWeek - int dayOfWeek))
    | Teenth ->
        let teenthDays = seq { 13 .. 19 } |> Seq.map (fun d -> new DateTime(year, month, d))
        teenthDays |> Seq.find (fun d -> d.DayOfWeek = dayOfWeek)