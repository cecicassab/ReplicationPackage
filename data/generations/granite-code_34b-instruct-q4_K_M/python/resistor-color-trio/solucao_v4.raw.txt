def label(colors):
    value = (
        (1 if colors[0] == "black" else 2 if colors[0] == "brown" else 3 if colors[0] == "red" else 4 if colors[0] == "orange" else 5 if colors[0] == "yellow" else 6 if colors[0] == "green" else 7 if colors[0] == "blue" else 8 if colors[0] == "violet" else 9 if colors[0] == "grey" else 0 if colors[0] == "white" else None) * 10
        + (1 if colors[1] == "black" else 2 if colors[1] == "brown" else 3 if colors[1] == "red" else 4 if colors[1] == "orange" else 5 if colors[1] == "yellow" else 6 if colors[1] == "green" else 7 if colors[1] == "blue" else 8 if colors[1] == "violet" else 9 if colors[1] == "grey" else 0 if colors[1] == "white" else None)
    )
    zeros = (1 if colors[2] == "black" else 2 if colors[2] == "brown" else 3 if colors[2] == "red" else 4 if colors[2] == "orange" else 5 if colors[2] == "yellow" else 6 if colors[2] == "green" else 7 if colors[2] == "blue" else 8 if colors[2] == "violet" else 9 if colors[2] == "grey" else 0 if colors[2] == "white" else None)
    if value is None or zeros is None:
        return "Invalid color"
    return f"{value * 10 ** zeros} ohms"