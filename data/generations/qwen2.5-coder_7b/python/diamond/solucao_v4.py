def rows(letter):
    n = ord(letter) - ord('A')
    result = []
    for i in range(n + 1):
        spaces = ' ' * (n - i)
        letter_row = spaces + chr(ord('A') + i) + spaces
        if i > 0:
            letter_row += spaces + chr(ord('A') + i) + spaces
        result.append(letter_row)
    for i in range(n - 1, -1, -1):
        result.append(result[i])
    return result