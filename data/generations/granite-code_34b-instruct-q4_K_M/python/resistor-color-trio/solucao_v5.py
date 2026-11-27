def label(colors):
    """
    >>> label(['orange', 'orange', 'black'])
    '33 ohms'
    >>> label(['orange', 'orange', 'red'])
    '3300 ohms'
    >>> label(['orange', 'orange', 'orange'])
    '33 kiloohms'
    >>> label(['orange', 'orange', 'yellow'])
    '330 kiloohms'
    >>> label(['orange', 'orange', 'green'])
    '3300 kiloohms'
    """
    color_code = {
        'black': 0,
        'brown': 1,
        'red': 2,
        'orange': 3,
        'yellow': 4,
        'green': 5,
        'blue': 6,
        'violet': 7,
        'grey': 8,
        'white': 9,
    }
    value = color_code[colors[0]] * 10 + color_code[colors[1]]
    if value > 51:
        value = value // 1000
        unit = 'kiloohms'
    else:
        unit = 'ohms'
    if colors[2] != 'black':
        value *= 10 ** color_code[colors[2]]
    return f'{value} {unit}'