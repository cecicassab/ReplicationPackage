def transpose(text):
    if not text:
        return ""
    
    # Split the input text into rows
    rows = text.split('\n')
    
    # Find the maximum row length
    max_length = max(len(row) for row in rows)
    
    # Pad rows to the left with spaces to make them all the same length
    padded_rows = [row.ljust(max_length) for row in rows]
    
    # Transpose the matrix
    transposed = [''.join(row[i] for row in padded_rows) for i in range(max_length)]
    
    # Join the transposed rows with newline characters
    return '\n'.join(transposed)