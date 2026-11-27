def rows(letter):
    if not letter.isalpha() or not letter.isupper():
        raise ValueError("Input must be a single uppercase letter")
    letter = letter.upper()
    size = ord(letter) - ord("A") + 1
    result = []
    for i in range(size):
        row = ""
        for j in range(size - i):
            row += " "
        for j in range(i + 1):
            row += chr(ord("A") + i - j)
        for j in range(i):
            row += chr(ord("A") + i - j - 1)
        result.append(row)
    for i in range(size - 2, -1, -1):
        result.append(result[i])
    return result