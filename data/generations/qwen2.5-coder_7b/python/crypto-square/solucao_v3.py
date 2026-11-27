import math

def cipher_text(plain_text):
    # Normalize the text: remove spaces and punctuation, and convert to lowercase
    normalized_text = ''.join(c.lower() for c in plain_text if c.isalnum())
    
    # Determine the dimensions of the rectangle
    length = len(normalized_text)
    r = int(math.sqrt(length))
    c = math.ceil(length / r)
    
    # Ensure the dimensions satisfy the conditions
    while r * c < length or c < r or c - r > 1:
        if r * c < length:
            r += 1
        elif c < r:
            c += 1
        elif c - r > 1:
            r += 1
    
    # Create the rectangle and fill it with the normalized text
    rectangle = [''] * r
    for i in range(length):
        rectangle[i % r] += normalized_text[i]
    
    # Read down the columns to get the encoded message
    encoded_message = ''.join(''.join(row[i] for row in rectangle) for i in range(c))
    
    # Pad the last chunks with a single trailing space if necessary
    encoded_message += ' ' * (c - len(encoded_message) % c)
    
    # Return the encoded message in chunks of r length, separated by spaces
    return ' '.join(encoded_message[i:i+r] for i in range(0, len(encoded_message), r))