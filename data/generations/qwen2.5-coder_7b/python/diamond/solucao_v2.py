def rows(letter):
    n = ord(letter) - ord('A')
    result = []
    for i in range(n + 1):
        spaces = ' ' * (n - i)
        if i == 0:
            result.append(spaces + 'A' + spaces)
        else:
            result.append(spaces + chr(ord('A') + i) + spaces + chr(ord('A') + i) + spaces)
    for i in range(n - 1, -1, -1):
        result.append(result[i])
    return result