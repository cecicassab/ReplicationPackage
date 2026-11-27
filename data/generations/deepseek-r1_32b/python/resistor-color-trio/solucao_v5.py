def label(colors):
    color_map = {
        'black': 0,
        'brown': 1,
        'red': 2,
        'orange': 3,
        'yellow': 4,
        'green': 5,
        'blue': 6,
        'violet': 7,
        'grey': 8,
        'white': 9
    }
    
    main = color_map[colors[0]] * 10 + color_map[colors[1]]
    exponent = color_map[colors[2]]
    total_ohms = main * (10 ** exponent)
    
    metric_prefixes = [
        ('gigaohms', 1e9),
        ('megaohms', 1e6),
        ('kiloohms', 1e3),
        ('ohms', 1)
    ]
    
    for prefix, base in metric_prefixes:
        if total_ohms >= base:
            value = total_ohms / base
            if value.is_integer():
                value_str = str(int(value))
            else:
                value_str = str(value)
            return f"{value_str} {prefix}"
    
    return f"{total_ohms} ohms"