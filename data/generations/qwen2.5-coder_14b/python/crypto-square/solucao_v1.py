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
    for i in range(length):
        rectangle[i % r] += normalized_text[i]
    
    # Encode the message by reading down the columns
    encoded_text = ''.join(rectangle)
    
    # Split the encoded text into chunks of length r
    chunks = [encoded_text[i:i+r] for i in range(0, len(encoded_text), r)]
    
    # Join the chunks with spaces
    return ' '.join(chunks)