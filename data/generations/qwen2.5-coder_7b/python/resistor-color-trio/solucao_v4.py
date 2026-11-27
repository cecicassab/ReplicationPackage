def label(colors):
    color_values = {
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
    
    main_value = color_values[colors[0]] * 10 + color_values[colors[1]]
    zero_count = color_values[colors[2]]
    
    if zero_count == 0:
        return f"{main_value} ohms"
    elif zero_count == 1:
        return f"{main_value} kiloohms"
    elif zero_count == 2:
        return f"{main_value} megaohms"
    elif zero_count == 3:
        return f"{main_value} gigaohms"
    else:
        return f"{main_value} ohms (10^{zero_count})"