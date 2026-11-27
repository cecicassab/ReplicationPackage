def cipher_text(plain_text):
    plain_text = ''.join(filter(str.isalnum, plain_text.lower()))
    length = len(plain_text)
    r = int(length ** 0.5)
    c = (length + r - 1) // r
    if r * c < length:
        r += 1
    encoded = [''] * c
    for i in range(length):
        encoded[i % c] += plain_text[i]
    return ' '.join(encoded)