def cipher_text(plain_text):
    # Normalize the plain text
    normalized_text = ''.join(filter(str.isalnum, plain_text)).lower()
    
    # Determine the dimensions of the rectangle
    length = len(normalized_text)
    r = int(length ** 0.5)
    c = r + 1 if r * r < length else r
    
    # Ensure the rectangle is as square as possible
    while r * c < length:
        c += 1
    
    # Create the rectangle and fill it with the normalized text
    rectangle = [''] * r
    for i in range(length):
        rectangle[i % r] += normalized_text[i]
    
    # Read down the columns to get the encoded text
    encoded_text = ''.join(''.join(row[i] for row in rectangle if i < len(row)) for i in range(c))
    
    # Pad the last chunks with a single trailing space if necessary
    encoded_text += ' ' * (c - len(encoded_text) % c)
    
    # Return the encoded text in chunks of r length
    return ' '.join(encoded_text[i:i + r] for i in range(0, len(encoded_text), r))