def cipher_text(plain_text):
    plain_text = plain_text.replace(" ", "").replace(",", "").replace(".", "").lower()
    rows = int(len(plain_text) ** 0.5)
    columns = rows
    if len(plain_text) % rows != 0:
        columns += 1
    if columns - rows > 1:
        columns += 1
    matrix = [plain_text[i:i + columns] for i in range(0, len(plain_text), columns)]
    cipher_text = ""
    for i in range(columns):
        for j in range(rows):
            if i + j * columns < len(plain_text):
                cipher_text += matrix[j][i]
    return cipher_text