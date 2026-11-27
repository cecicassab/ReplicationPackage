def transpose(text):
    lines = text.split('\n')
    max_length = max(len(line) for line in lines)
    transposed = ['' for _ in range(max_length)]
    
    for line in lines:
        for i, char in enumerate(line):
            transposed[i] += char
    
    return '\n'.join(transposed)