module Meetup

open System

type Week = First | Second | Third | Fourth | Last | Teenth

let meetup year month week dayOfWeek: DateTime =
    let firstDayOfMonth = DateTime(year, month, 1)
    let dayOfWeekInt = int (Enum.Parse(typeof<DayOfWeek>, dayOfWeek.ToString()))
    let daysToFirstDayOfWeek = (dayOfWeekInt - int firstDayOfMonth.DayOfWeek) % 7
    let firstDayOfWeek = firstDayOfMonth.AddDays(float daysToFirstDayOfWeek)

    match week with
    | First -> firstDayOfWeek
    | Second -> firstDayOfWeek.AddDays(7.0)
    | Third -> firstDayOfWeek.AddDays(14.0)
    | Fourth -> firstDayOfWeek.AddDays(21.0)
    | Last ->
        let lastDayOfMonth = DateTime(year, month + 1, 1).AddDays(-1.0)
        let lastDayOfWeek = lastDayOfMonth - (lastDayOfMonth.DayOfWeek - Enum.Parse(typeof<DayOfWeek>, dayOfWeek.ToString()) |> int)
        lastDayOfWeek
    | Teenth ->
        let teenthStart = DateTime(year, month, 13)
        teenthStart + (dayOfWeekInt - int teenthStart.DayOfWeek) % 7