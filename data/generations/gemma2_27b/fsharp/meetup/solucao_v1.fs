module Meetup

open System

type Week = First | Second | Third | Fourth | Last | Teenth

let meetup year month week dayOfWeek: DateTime =
    let firstDayOfMonth = DateTime(year, month, 1)
    let dayOfWeekInt = (int) dayOfWeek
    let mutable currentDay = firstDayOfMonth
    let mutable weekCount = 0

    while currentDay.Month = month do
        if (int) currentDay.DayOfWeek = dayOfWeekInt then
            weekCount <- weekCount + 1

        currentDay <- currentDay.AddDays(1.0)

    match week with
    | First -> firstDayOfMonth.AddDays(double(dayOfWeekInt - (int) firstDayOfMonth.DayOfWeek))
    | Second -> firstDayOfMonth.AddDays(double(7.0 + dayOfWeekInt - (int) firstDayOfMonth.DayOfWeek))
    | Third -> firstDayOfMonth.AddDays(double(14.0 + dayOfWeekInt - (int) firstDayOfMonth.DayOfWeek))
    | Fourth -> firstDayOfMonth.AddDays(double(21.0 + dayOfWeekInt - (int) firstDayOfMonth.DayOfWeek))
    | Last ->
        let lastDayOfMonth = DateTime(year, month + 1, 1).AddDays(-1.0)
        lastDayOfMonth.AddDays(double(dayOfWeekInt - (int) lastDayOfMonth.DayOfWeek))
    | Teenth ->
        firstDayOfMonth.AddDays(double(13.0 + dayOfWeekInt - (int) firstDayOfMonth.DayOfWeek))