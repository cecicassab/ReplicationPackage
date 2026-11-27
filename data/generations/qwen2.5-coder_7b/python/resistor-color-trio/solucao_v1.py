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
    
    multiplier = 10 ** color_map[colors[2]]
    value = color_map[colors[0]] * 10 + color_map[colors[1]]
    
    if multiplier >= 1000:
        value /= 1000
        unit = "kiloohms"
    else:
        unit = "ohms"
    
    return f"{value} {unit}"