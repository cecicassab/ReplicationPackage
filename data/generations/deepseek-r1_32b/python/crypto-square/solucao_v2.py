import math

def cipher_text(plain_text):
    normalized = ''.join([c.lower() for c in plain_text if c.isalnum()])
    L = len(normalized)
    if L == 0:
        return ''
    r = math.floor(math.sqrt(L))
    if r == 0:
        r = 1
    c = math.ceil(L / r)
    if c > r + 1:
        r += 1
        c = math.ceil(L / r)
    total_length = r * c
    padded = normalized.ljust(total_length)
    grid = []
    for i in range(r):
        start = i * c
        end = start + c
        row = padded[start:end]
        grid.append(row)
    cipher = []
    for col in range(c):
        for row in range(r):
            cipher.append(grid[row][col])
    cipher_text_str = ''.join(cipher)
    chunks = [cipher_text_str[i*r : (i+1)*r] for i in range(c)]
    return ' '.join(chunks)