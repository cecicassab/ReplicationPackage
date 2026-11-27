def cipher_text(plain_text):
    import math
    import re
    
    # Normalize the text
    normalized_text = re.sub(r'[^a-zA-Z0-9]', '', plain_text).lower()
    
    # Calculate the number of columns and rows
    length = len(normalized_text)
    c = math.ceil(math.sqrt(length))
    r = math.ceil(length / c)
    
    # Create the rectangle
    rectangle = [normalized_text[i:i+c] for i in range(0, length, c)]
    
    # Pad the last row if necessary
    if len(rectangle[-1]) < c:
        rectangle[-1] += ' ' * (c - len(rectangle[-1]))
    
    # Read down the columns
    encoded_text = ''.join(rectangle[j][i] for i in range(c) for j in range(r))
    
    # Split the encoded text into chunks of r length
    chunks = [encoded_text[i:i+r] for i in range(0, len(encoded_text), r)]
    
    # Join the chunks with spaces
    return ' '.join(chunks)