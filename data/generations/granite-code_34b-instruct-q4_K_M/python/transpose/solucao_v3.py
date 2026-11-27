def transpose(text):
    return '\n'.join(map(''.join, zip(*text.splitlines())))