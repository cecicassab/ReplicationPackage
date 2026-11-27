def label(colors):
    color_map = {
        "black": 0,
        "brown": 1,
        "red": 2,
        "orange": 3,
        "yellow": 4,
        "green": 5,
        "blue": 6,
        "violet": 7,
        "grey": 8,
        "white": 9
    }
    
    first_digit = color_map[colors[0]]
    second_digit = color_map[colors[1]]
    multiplier = color_map[colors[2]]
    
    resistance_value = (first_digit * 10 + second_digit) * (10 ** multiplier)
    
    if resistance_value >= 1000:
        resistance_value /= 1000
        return f"{int(resistance_value)} kiloohms"
    else:
        return f"{resistance_value} ohms"