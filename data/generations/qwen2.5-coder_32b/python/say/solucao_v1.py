def say(number):
    if number < 0 or number > 999_999_999_999:
        raise ValueError("input out of range")

    units = ["", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"]
    teens = ["ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen"]
    tens = ["", "", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety"]
    thousands = ["", "thousand", "million", "billion"]

    def three_digit_number_to_words(n):
        if n == 0:
            return ""
        elif n < 10:
            return units[n]
        elif n < 20:
            return teens[n - 10]
        elif n < 100:
            return tens[n // 10] + (" " + units[n % 10] if n % 10 != 0 else "")
        else:
            return units[n // 100] + " hundred" + (" " + three_digit_number_to_words(n % 100) if n % 100 != 0 else "")

    words = []
    chunk_size = 1000
    for i in range(4):
        chunk = number % chunk_size
        if chunk != 0:
            words.insert(0, three_digit_number_to_words(chunk) + (" " + thousands[i] if i > 0 else ""))
        number //= chunk_size

    return " ".join(words).strip()