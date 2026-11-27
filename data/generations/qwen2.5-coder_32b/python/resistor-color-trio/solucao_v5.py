class ResistorColor:
    COLOR_VALUES = {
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

    def __init__(self, colors):
        self.colors = colors

    def value(self):
        main_value = int(f"{self.COLOR_VALUES[self.colors[0]]}{self.COLOR_VALUES[self.colors[1]]}")
        multiplier = 10 ** self.COLOR_VALUES[self.colors[2]]
        resistance = main_value * multiplier
        if resistance >= 1000:
            return f"{resistance // 1000} kiloohms"
        return f"{resistance} ohms"

def label(colors):
    resistor = ResistorColor(colors)
    return resistor.value()