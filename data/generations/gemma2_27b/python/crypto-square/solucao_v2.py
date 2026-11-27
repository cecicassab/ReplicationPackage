def cipher_text(plain_text):
    plain_text = ''.join(filter(str.isalpha, plain_text)).lower()
    length = len(plain_text)
    c = 0
    r = 0
    while r * c < length:
        if c >= r:
            r += 1
        c += 1
    matrix = [['' for _ in range(c)] for _ in range(r)]
    i = 0
    for row in range(r):
        for col in range(c):
            if i < length:
                matrix[row][col] = plain_text[i]
                i += 1
    encoded_text = ''
    for col in range(c):
        for row in range(r):
            encoded_text += matrix[row][col]
        encoded_text += ' '
    return encoded_text.strip()