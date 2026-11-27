def cipher_text(plain_text):
    plain_text = plain_text.replace(" ", "").replace(",", "").replace(".", "").lower()
    r = int(len(plain_text) ** 0.5)
    c = (r * r + r) // 2
    while c * r < len(plain_text):
        c += 1
    matrix = [plain_text[i:i+c] for i in range(0, len(plain_text), c)]
    cipher_text = ""
    for i in range(c):
        for j in range(r):
            if j < len(matrix[i]):
                cipher_text += matrix[i][j]
    return cipher_text