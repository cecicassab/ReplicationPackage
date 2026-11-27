def cipher_text(plain_text):
    plain_text = ''.join(filter(str.isalpha, plain_text)).lower()
    length = len(plain_text)
    c = 0
    r = 0
    while c * r < length:
        if c >= r:
            r += 1
        else:
            c += 1
    matrix = [['' for _ in range(c)] for _ in range(r)]
    k = 0
    for i in range(r):
        for j in range(c):
            if k < length:
                matrix[i][j] = plain_text[k]
                k += 1
    encoded_text = ''
    for j in range(c):
        for i in range(r):
            encoded_text += matrix[i][j]
        encoded_text += ' '
    return encoded_text.strip()