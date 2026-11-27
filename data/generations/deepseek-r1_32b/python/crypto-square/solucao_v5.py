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
    else:
        if (r + 1) * r >= L:
            c = r + 1
        else:
            r += 1
            c = r
    
    # Pad the normalized text to make its length equal to r*c
    padded = normalized.ljust(r * c)
    
    # Split into rows
    rows = [padded[i*c : (i+1)*c] for i in range(r)]
    
    # Read columns to form the cipher text
    columns = zip(*rows)
    cipher = ''.join(''.join(col) for col in columns)
    
    # Split the cipher into c chunks of r length each
    chunks = [cipher[i*r : (i+1)*r] for i in range(c)]
    
    # Join the chunks with spaces
    return ' '.join(chunks)