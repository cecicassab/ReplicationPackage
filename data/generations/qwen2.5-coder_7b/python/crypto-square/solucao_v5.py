def cipher_text(plain_text):
    plain_text = ''.join(filter(str.isalnum, plain_text)).lower()
    length = len(plain_text)
    r = int(length ** 0.5)
    c = r + (1 if r * r < length else 0)
    while r * c < length:
        c += 1
    encoded = [''] * c
    for i in range(length):
        encoded[i % c] += plain_text[i]
    return ' '.join(encoded)