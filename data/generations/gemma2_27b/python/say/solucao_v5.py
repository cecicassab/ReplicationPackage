def say(number):
    if number < 0 or number > 999999999999:
        raise ValueError("input out of range")
    
    def say_under_thousand(n):
        ones = ["", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"]
        teens = ["ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen"]
        tens = ["", "", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety"]

        if n < 10:
            return ones[n]
        elif 10 <= n <= 19:
            return teens[n - 10]
        elif 20 <= n <= 99:
            return tens[n // 10] + (" " + ones[n % 10] if n % 10 != 0 else "")
        else:
            return ones[n // 100] + " hundred" + (" " + say_under_thousand(n % 100) if n % 100 != 0 else "")

    def say_large_number(n, unit):
        if n == 0:
            return ""
        return say_under_thousand(n) + " " + unit + (" " + say(n % 1000) if n % 1000 != 0 else "")

    if number < 1000:
        return say_under_thousand(number)
    elif number < 1000000:
        return say_under_thousand(number // 1000) + " thousand" + (" " + say(number % 1000) if number % 1000 != 0 else "")
    elif number < 1000000000:
        return say_under_thousand(number // 1000000) + " million" + (" " + say(number % 1000000) if number % 1000000 != 0 else "")
    elif number < 1000000000000:
        return say_under_thousand(number // 1000000000) + " billion" + (" " + say(number % 1000000000) if number % 1000000000 != 0 else "")
    else:
        return say_under_thousand(number // 1000000000000) + " trillion" + (" " + say(number % 1000000000000) if number % 1000000000000 != 0 else "")