def rows(letter):
    pos = ord(letter) - ord('A') + 1
    width = 2 * pos - 1
    result = []
    center = (width - 1) // 2
    for row in range(width):
        level = min(row, (width - 1) - row)
        letter_char = chr(ord('A') + level)
        row_list = [' '] * width
        if level == 0:
            row_list[center] = letter_char
        else:
            row_list[center - level] = letter_char
            row_list[center + level] = letter_char
        result.append(''.join(row_list))
    return result