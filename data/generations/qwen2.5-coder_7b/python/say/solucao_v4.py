def say(number):
    if number < 0:
        raise ValueError("input out of range")
    if number > 999999999999:
        raise ValueError("input out of range")
    
    units = ["", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"]
    teens = ["ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen"]
    tens = ["", "ten", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety"]
    thousands = ["", "thousand", "million", "billion"]
    
    def helper(num):
        if num == 0:
            return ""
        elif num < 10:
            return units[num] + " "
        elif num < 20:
            return teens[num - 10] + " "
        elif num < 100:
            return tens[num // 10] + " " + helper(num % 10)
        else:
            return units[num // 100] + " hundred " + helper(num % 100)
    
    result = ""
    i = 0
    while number > 0:
        if number % 1000 != 0:
            result = helper(number % 1000) + thousands[i] + ", " + result
        number //= 1000
        i += 1
    
    return result.strip().replace(", ,", ",")