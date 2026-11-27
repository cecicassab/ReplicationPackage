def transpose(text):
    if not text:
        return ""
    
    # Split the input text into lines
    lines = text.split('\n')
    
    # Find the maximum length of the lines
    max_length = max(len(line) for line in lines)
    
    # Pad each line to the left with spaces to make them all the same length
    padded_lines = [line.ljust(max_length) for line in lines]
    
    # Transpose the matrix
    transposed = [''.join(line[i] for line in padded_lines) for i in range(max_length)]
    
    # Join the transposed lines with newline characters
    return '\n'.join(transposed)