def cipher_text(plain_text):
    import math
    import re

    # Normalize the text
    normalized_text = re.sub(r'[^a-zA-Z0-9]', '', plain_text).lower()
    length = len(normalized_text)
    
    # Determine the number of columns and rows
    c = math.ceil(math.sqrt(length))
    r = math.ceil(length / c)
    
    # Create the rectangle
    rectangle = [normalized_text[i:i+c] for i in range(0, length, c)]
    
    # Read down the columns
    encoded_text = []
    for col in range(c):
        for row in range(r):
            if col < len(rectangle[row]):
                encoded_text.append(rectangle[row][col])
    
    # Chunk the encoded text
    chunks = [''.join(encoded_text[i:i+r]) for i in range(0, len(encoded_text), r)]
    
    # Pad the last chunk if necessary
    if len(chunks[-1]) < r:
        chunks[-1] += ' ' * (r - len(chunks[-1]))
    
    return ' '.join(chunks)