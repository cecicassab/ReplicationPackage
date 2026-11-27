module Meetup

open System

type Week = First | Second | Third | Fourth | Last | Teenth

let meetup year month week dayOfWeek: DateTime =
    let firstDayOfMonth = DateTime(year, month, 1)
    let dayOfWeekInt = (int) dayOfWeek
    let mutable currentDay = firstDayOfMonth
    let mutable weekCount = 0

    while currentDay.Month = month do
        if currentDay.DayOfWeek = dayOfWeek then
            weekCount <- weekCount + 1

        currentDay <- currentDay.AddDays(1.0)

    match week with
    | First ->
        if weekCount = 0 then
            currentDay <- currentDay.AddDays(-7.0)
        currentDay
    | Second ->
        if weekCount < 2 then
            currentDay <- currentDay.AddDays(-7.0)
        currentDay
    | Third ->
        if weekCount < 3 then
            currentDay <- currentDay.AddDays(-7.0)
        currentDay
    | Fourth ->
        if weekCount < 4 then
            currentDay <- currentDay.AddDays(-7.0)
        currentDay
    | Last ->
        while currentDay.Month = month do
            currentDay <- currentDay.AddDays(1.0)
        currentDay <- currentDay.AddDays(-7.0)
        currentDay
    | Teenth ->
        let mutable teenthDay = DateTime(year, month, 13)
        while teenthDay.DayOfWeek <> dayOfWeek do
            teenthDay <- teenthDay.AddDays(1.0)
        teenthDay