def say(number):
    if number < 0 or number > 999999999999:
        raise ValueError("input out of range")
    
    def say_under_thousand(n):
        ones = ["", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"]
        teens = ["ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen"]
        tens = ["", "", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety"]

        if n < 10:
            return ones[n]
        elif n < 20:
            return teens[n - 10]
        elif n < 100:
            return tens[n // 10] + (" " + ones[n % 10] if n % 10 != 0 else "")
        else:
            return ones[n // 100] + " hundred" + (" " + say_under_thousand(n % 100) if n % 100 != 0 else "")

    def say_large_number(n):
        units = ["", "thousand", "million", "billion"]
        result = ""
        for i in range(len(units) - 1, -1, -1):
            if n // (1000 ** i) > 0:
                result += say_under_thousand(n // (1000 ** i)) + " " + units[i] + (" " if n % (1000 ** i) != 0 else "")
                n %= 1000 ** i
        return result.strip()

    return say_large_number(number)