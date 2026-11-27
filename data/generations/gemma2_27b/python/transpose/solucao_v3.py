def transpose(text):
    lines = text.splitlines()
    max_len = max(len(line) for line in lines)
    transposed = []
    for col in range(max_len):
        new_line = ''
        for row in range(len(lines)):
            if col < len(lines[row]):
                new_line += lines[row][col]
            else:
                new_line += ' '
        transposed.append(new_line)
    return '\n'.join(transposed)