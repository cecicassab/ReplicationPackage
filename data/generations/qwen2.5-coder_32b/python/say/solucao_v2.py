def say(number):
    if number < 0 or number > 999_999_999_999:
        raise ValueError("input out of range")

    units = ["", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"]
    teens = ["", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen"]
    tens = ["", "ten", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety"]
    thousands = ["", "thousand", "million", "billion"]

    def two_digit_number_to_words(n):
        if 10 < n < 20:
            return teens[n - 10]
        elif n >= 20:
            ten, unit = divmod(n, 10)
            return tens[ten] + ("-" + units[unit] if unit else "")
        else:
            return units[n]

    def three_digit_number_to_words(n):
        hundred, remainder = divmod(n, 100)
        if hundred and remainder:
            return units[hundred] + " hundred " + two_digit_number_to_words(remainder)
        elif hundred:
            return units[hundred] + " hundred"
        else:
            return two_digit_number_to_words(remainder)

    if number == 0:
        return "zero"

    words = []
    for i, chunk in enumerate(reversed([int(part) for part in f"{number:012d}"[::3]])):
        if chunk:
            words.append(three_digit_number_to_words(chunk) + " " + thousands[i] if thousands[i] else three_digit_number_to_words(chunk))
    return " ".join(reversed(words)).strip()