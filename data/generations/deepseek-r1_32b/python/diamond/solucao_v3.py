def rows(letter):
    n = 2 * (ord(letter) - ord('A')) + 1
    max_level = (n - 1) // 2
    result = []
    for i in range(n):
        level = min(i, n - 1 - i)
        current_letter = chr(ord('A') + level)
        if level == 0:
            letters_part = current_letter
        else:
            letters_part = current_letter + ' ' * (2 * level - 1) + current_letter
        leading_spaces = ' ' * (max_level - level)
        row = leading_spaces + letters_part + leading_spaces
        result.append(row)
    return result