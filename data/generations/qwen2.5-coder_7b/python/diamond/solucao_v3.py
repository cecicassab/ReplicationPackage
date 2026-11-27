def rows(letter):
    n = ord(letter) - ord('A')
    result = []
    for i in range(n + 1):
        spaces = ' ' * (n - i)
        middle = chr(ord('A') + i)
        if i > 0:
            middle = middle + middle
        result.append(spaces + middle + spaces)
    for i in range(n - 1, -1, -1):
        result.append(result[i])
    return result