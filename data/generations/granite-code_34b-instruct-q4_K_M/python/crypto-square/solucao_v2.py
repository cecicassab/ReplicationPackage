def cipher_text(plain_text):
    plain_text = plain_text.replace(" ", "").replace(",", "").replace(".", "").lower()
    columns = int(len(plain_text) ** 0.5)
    rows = int(len(plain_text) / columns) + 1
    if columns - rows > 1:
        columns += 1
    if columns * rows - len(plain_text) > 0:
        plain_text += " " * (columns * rows - len(plain_text))
    cipher_text = ""
    for i in range(columns):
        for j in range(rows):
            cipher_text += plain_text[i + j * columns]
        cipher_text += " "
    return cipher_text.strip()