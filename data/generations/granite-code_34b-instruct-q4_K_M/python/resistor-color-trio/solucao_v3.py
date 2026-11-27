def label(colors):
    value = int(''.join(str(band_colors.index(color)) for color in colors[:-1]))
    zeros = colors[-1]
    if zeros == 'black':
        return f'{value} ohms'
    elif zeros == 'brown':
        return f'{value} kiloohms'
    elif zeros == 'red':
        return f'{value} megohms'
    elif zeros == 'orange':
        return f'{value} gigohms'
    elif zeros == 'yellow':
        return f'{value} tairohms'
    elif zeros == 'green':
        return f'{value} petaohms'
    elif zeros == 'blue':
        return f'{value} exaohms'
    elif zeros == 'violet':
        return f'{value} zettaohms'
    elif zeros == 'grey':
        return f'{value} yottaohms'
    else:
        return f'{value} ohms'