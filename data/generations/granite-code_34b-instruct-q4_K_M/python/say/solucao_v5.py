def say(number):
    if number < 0 or number > 999999999999:
        raise ValueError("input out of range")
    if number == 0:
        return "zero"
    words = []
    if number >= 1000000000:
        words.append(say_digit(number // 1000000000) + " billion")
        number %= 1000000000
    if number >= 1000000:
        words.append(say_digit(number // 1000000) + " million")
        number %= 1000000
    if number >= 1000:
        words.append(say_digit(number // 1000) + " thousand")
        number %= 1000
    if number >= 100:
        words.append(say_digit(number // 100) + " hundred")
        number %= 100
    if number > 0:
        words.append(say_digit(number))
    return " ".join(words)

def say_digit(digit):
    digits = ["", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"]
    teens = ["", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen"]
    tens = ["", "", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety"]
    if digit < 10:
        return digits[digit]
    if digit < 20:
        return teens[digit - 10]
    if digit < 100:
        return tens[digit // 10] + (" " + digits[digit % 10] if digit % 10 > 0 else "")
    if digit < 1000:
        return digits[digit // 100] + " hundred" + (" and " + say_digit(digit % 100) if digit % 100 > 0 else "")
    raise ValueError("input out of range")