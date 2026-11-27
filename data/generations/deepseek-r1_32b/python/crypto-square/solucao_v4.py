import math

def cipher_text(plain_text):
    # Normalize the input: remove spaces and punctuation, convert to lowercase
    normalized = ''.join([c.lower() for c in plain_text if c.isalnum()])
    L = len(normalized)
    if L == 0:
        return ''
    
    # Determine the number of rows (r) and columns (c)
    r = math.floor(math.sqrt(L))
    if r * r >= L:
        c = r
    elif r * (r + 1) >= L:
        c = r + 1
    else:
        r += 1
        c = r
    
    # Pad the normalized string to make its length equal to r * c
    padded = normalized.ljust(r * c)
    
    # Create the grid with r rows, each of length c
    grid = [padded[i * c : (i + 1) * c] for i in range(r)]
    
    # Build the cipher text by reading down the columns
    cipher = []
    for j in range(c):
        for i in range(r):
            cipher.append(grid[i][j])
    cipher_text = ''.join(cipher)
    
    # Split the cipher text into c chunks of r characters each
    chunks = [cipher_text[i * r : (i + 1) * r] for i in range(c)]
    
    # Join the chunks with spaces and return
    return ' '.join(chunks)