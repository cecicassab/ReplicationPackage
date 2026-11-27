def transpose(text):
    lines = text.splitlines()
    max_len = max(len(line) for line in lines)
    transposed = []
    for col in range(max_len):
        transposed_line = ''
        for row in range(len(lines)):
            if col < len(lines[row]):
                transposed_line += lines[row][col]
            else:
                transposed_line += ' '
        transposed.append(transposed_line)
    return '\n'.join(transposed)