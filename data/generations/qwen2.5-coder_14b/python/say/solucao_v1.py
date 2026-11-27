class NumberToWords:
    def __init__(self):
        self.ones = ["", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"]
        self.teens = ["ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen"]
        self.tens = ["", "", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety"]
        self.thousands = ["", "thousand", "million", "billion"]

    def say(self, number):
        if number < 0 or number > 999_999_999_999:
            raise ValueError("input out of range")
        
        if number == 0:
            return "zero"
        
        words = []
        i = 0
        
        while number > 0:
            if number % 1000 != 0:
                words.append(self.helper(number % 1000) + " " + self.thousands[i])
            number //= 1000
            i += 1
        
        return ' '.join(words).strip()

    def helper(self, number):
        if number < 10:
            return self.ones[number]
        elif number < 20:
            return self.teens[number - 10]
        elif number < 100:
            return self.tens[number // 10] + (" " + self.ones[number % 10] if number % 10 != 0 else "")
        else:
            return self.ones[number // 100] + " hundred" + (" " + self.helper(number % 100) if number % 100 != 0 else "")

# Required function signature
def say(number):
    converter = NumberToWords()
    return converter.say(number)