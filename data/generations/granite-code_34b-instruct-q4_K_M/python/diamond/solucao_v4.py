def rows(letter):
    """
    >>> rows('A')
    ['A']
    >>> rows('C')
    ['  A  ', ' B B ', 'C   C', ' B B ', '  A  ']
    >>> rows('E')
    ['    A    ', '   B B   ', '  C   C  ', ' D     D ', 'E       E', ' D     D ', '  C   C  ', '   B B   ', '    A    ']
    """
    letter_code = ord(letter)
    top = [chr(letter_code - i) + ' ' * (i * 2 - 1) + chr(letter_code - i) for i in range(letter_code - 64)]
    bottom = [chr(65 + i) + ' ' * (i * 2 - 1) + chr(65 + i) for i in range(letter_code - 64 - 2, -1, -1)]
    return top + bottom[::-1]