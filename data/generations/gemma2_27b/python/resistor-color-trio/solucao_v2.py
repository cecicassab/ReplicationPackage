def label(colors):
    color_values = {'black': 0, 'brown': 1, 'red': 2, 'orange': 3, 'yellow': 4, 'green': 5, 'blue': 6, 'violet': 7, 'grey': 8, 'white': 9}
    main_value = int(str(color_values[colors[0]]) + str(color_values[colors[1]]))
    zeros = color_values[colors[2]]
    value = main_value * (10 ** zeros)
    if value >= 1000:
        return f"{value // 1000} kiloohms"
    else:
        return f"{value} ohms"