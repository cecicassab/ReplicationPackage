def cipher_text(plain_text):
    plain_text = ''.join(filter(str.isalnum, plain_text)).lower()
    length = len(plain_text)
    c = 0
    r = 0
    for i in range(length, 0, -1):
        if length % i == 0 and i >= length // i and i - (length // i) <= 1:
            c = i
            r = length // i
            break
    encoded_text = [''] * c
    for i in range(length):
        encoded_text[i % c] += plain_text[i]
    return ' '.join(encoded_text)