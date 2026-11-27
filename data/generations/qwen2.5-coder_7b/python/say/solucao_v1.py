def say(number):
    if number < 0:
        raise ValueError("input out of range")
    if number > 999999999999:
        raise ValueError("input out of range")
    
    units = ["", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"]
    teens = ["ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen"]
    tens = ["", "", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety"]
    thousands = ["", "thousand", "million", "billion"]
    
    def helper(n):
        if n == 0:
            return ""
        elif n < 10:
            return units[n] + " "
        elif n < 20:
            return teens[n - 10] + " "
        elif n < 100:
            return tens[n // 10] + " " + helper(n % 10)
        else:
            return units[n // 100] + " hundred " + helper(n % 100)
    
    if number == 0:
        return "zero"
    
    result = ""
    i = 0
    while number > 0:
        if number % 1000 != 0:
            result = helper(number % 1000) + thousands[i] + ", " + result
        number //= 1000
        i += 1
    
    return result.strip(", ")