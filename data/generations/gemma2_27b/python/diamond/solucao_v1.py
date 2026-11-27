def rows(letter):
    alphabet = 'ABCDEFGHIJKLMNOPQRSTUVWXYZ'
    letter_index = alphabet.index(letter)
    for i in range(letter_index + 1):
        spaces = ' ' * (letter_index - i)
        print(f'{spaces}{alphabet[i]}{" " * (2 * i) if i > 0 else ""}{alphabet[i]}{spaces}')
    for i in range(letter_index - 1, -1, -1):
        spaces = ' ' * (letter_index - i)
        print(f'{spaces}{alphabet[i]}{" " * (2 * i) if i > 0 else ""}{alphabet[i]}{spaces}')