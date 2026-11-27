def rows(letter):
    n = ord(letter) - ord('A') + 1
    total_rows = 2 * n - 1
    result = []
    for i in range(total_rows):
        level = min(i, total_rows - 1 - i)
        current_letter = chr(ord('A') + level)
        leading_spaces = (n - 1) - level
        if i == 0 or i == total_rows - 1:
            row = ' ' * leading_spaces + current_letter + ' ' * leading_spaces
        else:
            middle_spaces = (2 * n - 1) - 2 * leading_spaces - 2
            row = ' ' * leading_spaces + current_letter + ' ' * middle_spaces + current_letter + ' ' * leading_spaces
        result.append(row)
    return result