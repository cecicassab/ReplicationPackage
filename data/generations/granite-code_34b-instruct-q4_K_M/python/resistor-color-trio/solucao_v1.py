def label(colors):
    ohms = int(''.join(str(band_colors.index(color)) for color in colors[:-1]))
    magnitude = 'ohms'
    if ohms >= 1000:
        ohms /= 1000
        magnitude = 'kiloohms'
    return f'{ohms} {magnitude}'

band_colors = ['black', 'brown', 'red', 'orange', 'yellow', 'green', 'blue', 'violet', 'grey', 'white']