def label(colors):
    color_code = {
        "black": 0,
        "brown": 1,
        "red": 2,
        "orange": 3,
        "yellow": 4,
        "green": 5,
        "blue": 6,
        "violet": 7,
        "grey": 8,
        "white": 9,
    }

    value = color_code[colors[0]] * 10 + color_code[colors[1]]
    zeros = color_code[colors[2]]

    if value > 51:
        value, zeros = value - 50, zeros + 1

    if zeros > 0:
        value *= 10 ** zeros

    if value >= 1000:
        value /= 1000
        unit = "kiloohms"
    else:
        unit = "ohms"

    return f"{value} {unit}"