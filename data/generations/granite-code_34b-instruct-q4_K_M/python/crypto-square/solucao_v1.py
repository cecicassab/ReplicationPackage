def cipher_text(plain_text):
    plain_text = plain_text.replace(" ", "").replace(",", "").replace(".", "").replace("!", "").replace("?", "").lower()
    size = int(len(plain_text) ** 0.5)
    if len(plain_text) % size == 0:
        size += 1
    if size - int(len(plain_text) / size) > 1:
        size += 1
    if size > len(plain_text):
        size = len(plain_text)
    if len(plain_text) % size != 0:
        plain_text += " " * (size - len(plain_text) % size)
    cipher_text = ""
    for i in range(size):
        for j in range(int(len(plain_text) / size)):
            cipher_text += plain_text[i + j * size]
        cipher_text += " "
    return cipher_text.strip()