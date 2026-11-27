import math
import re

def cipher_text(plain_text):
    # Normalize the input text
    normalized_text = re.sub(r'[^a-zA-Z0-9]', '', plain_text).lower()
    
    # Calculate the dimensions of the rectangle
    length = len(normalized_text)
    c = math.ceil(math.sqrt(length))
    r = math.ceil(length / c)
    
    # Create the rectangle
    rectangle = [''] * r
    for i, char in enumerate(normalized_text):
        rectangle[i % r] += char
    
    # Read down the columns to create the encoded message
    encoded_message = ''.join(rectangle)
    
    # Split the encoded message into chunks of r length
    chunks = [encoded_message[i:i + r] for i in range(0, len(encoded_message), r)]
    
    # Pad the last chunk if necessary
    if len(chunks[-1]) < r:
        chunks[-1] += ' ' * (r - len(chunks[-1]))
    
    # Join the chunks with spaces
    return ' '.join(chunks)