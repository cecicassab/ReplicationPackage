def say(number):
    if number < 0:
        raise ValueError("input out of range")
    elif number > 999999999999:
        raise ValueError("input out of range")
    else:
        return number