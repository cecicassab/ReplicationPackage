class ResistorColorDuo:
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

    @staticmethod
    def label(colors):
        first_digit = ResistorColorDuo.COLOR_VALUES[colors[0]]
        second_digit = ResistorColorDuo.COLOR_VALUES[colors[1]]
        multiplier = ResistorColorDuo.COLOR_VALUES[colors[2]]
        
        resistance_value = (first_digit * 10 + second_digit) * (10 ** multiplier)
        
        if resistance_value >= 1000:
            resistance_value /= 1000
            return f"{int(resistance_value)} kiloohms"
        else:
            return f"{resistance_value} ohms"