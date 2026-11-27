def say(number):
    if number < 0:
        raise ValueError("input out of range")
    elif number > 999999999999:
        raise ValueError("input out of range")
    else:
        return convert_to_english(number)

def convert_to_english(number):
    units = ["zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen"]
    teens = ["", "", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety"]
    tens = ["", "ten", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety"]
    hundreds = ["", "one hundred", "two hundred", "three hundred", "four hundred", "five hundred", "six hundred", "seven hundred", "eight hundred", "nine hundred"]
    thousands = ["", "thousand", "million", "billion"]

    if number == 0:
        return units[0]
    elif number < 20:
        return units[number]
    elif number < 100:
        return teens[number // 10] + (" " + units[number % 10] if number % 10 != 0 else "")
    elif number < 1000:
        return hundreds[number // 100] + (" and " + convert_to_english(number % 100) if number % 100 != 0 else "")
    elif number < 1000000:
        return convert_to_english(number // 1000) + " " + thousands[1] + (" and " + convert_to_english(number % 1000) if number % 1000 != 0 else "")
    elif number < 1000000000:
        return convert_to_english(number // 1000000) + " " + thousands[2] + (" and " + convert_to_english(number % 1000000) if number % 1000000 != 0 else "")
    elif number < 1000000000000:
        return convert_to_english(number // 1000000000) + " " + thousands[3] + (" and " + convert_to_english(number % 1000000000) if number % 1000000000 != 0 else "")
    else:
        raise ValueError("input out of range")