def transpose(text):
    if not text:
        return ""
    
    lines = text.split('\n')
    max_length = max(len(line) for line in lines)
    
    # Pad lines with spaces to the left to make them all the same length
    padded_lines = [line.ljust(max_length) for line in lines]
    
    # Transpose the matrix
    transposed = [''.join(row[i] for row in padded_lines) for i in range(max_length)]
    
    # Remove trailing spaces from each row in the transposed matrix
    transposed = [line.rstrip() for line in transposed]
    
    return '\n'.join(transposed)