def rows(letter):
    alphabet = 'ABCDEFGHIJKLMNOPQRSTUVWXYZ'
    letter_index = alphabet.index(letter)
    for i in range(letter_index + 1):
        spaces = ' ' * (letter_index - i)
        letters = alphabet[i] if i == 0 else alphabet[i] + alphabet[i]
        print(spaces + letters + spaces)
    for i in range(letter_index, 0, -1):
        spaces = ' ' * (letter_index - i + 1)
        letters = alphabet[i - 1] if i == 1 else alphabet[i - 1] + alphabet[i - 1]
        print(spaces + letters + spaces)