def transpose(text):
    if not text:
        return ""
    
    lines = text.split('\n')
    max_length = max(len(line) for line in lines)
    
    # Pad lines with spaces to the left to make them all the same length
    padded_lines = [line.ljust(max_length) for line in lines]
    
    # Transpose the matrix
    transposed = [''.join(line[i] for line in padded_lines) for i in range(max_length)]
    
    return '\n'.join(transposed)