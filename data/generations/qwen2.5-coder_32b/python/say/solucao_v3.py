def say(number):
    if number < 0 or number > 999999999999:
        raise ValueError("input out of range")
    
    units = ["", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"]
    teens = ["ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen"]
    tens = ["", "", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety"]
    thousands = ["", "thousand", "million", "billion"]
    
    def helper(n):
        if n == 0:
            return ""
        elif n < 10:
            return units[n]
        elif n < 20:
            return teens[n - 10]
        elif n < 100:
            return tens[n // 10] + (" " + helper(n % 10) if n % 10 != 0 else "")
        else:
            return units[n // 100] + " hundred" + (" " + helper(n % 100) if n % 100 != 0 else "")
    
    result = []
    for i, chunk in enumerate(reversed([int(part) for part in "{:012d}".format(number).split(',')])):
        if chunk != 0:
            result.append(helper(chunk) + " " + thousands[i])
    
    return " ".join(result).strip()