def cipher_text(plain_text):
    plain_text = plain_text.lower().replace(" ", "").replace(",", "").replace(".", "")
    c = int(len(plain_text) ** 0.5)
    r = int(len(plain_text) / c)
    if c * r < len(plain_text):
        r += 1
    if abs(c - r) > 1:
        c += 1
    if c * r < len(plain_text):
        r += 1
    cipher_text = ""
    for i in range(0, c):
        for j in range(0, r):
            if i + j * c < len(plain_text):
                cipher_text += plain_text[i + j * c]
            else:
                cipher_text += " "
    return cipher_text