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
    top_half = [chr(i) for i in range(65, letter_code + 1)]
    bottom_half = [chr(i) for i in range(letter_code, 64, -1)]
    diamond = []
    for i in range(len(top_half)):
        row = ' ' * (len(bottom_half) - i) + top_half[i] + ' ' * (i * 2) + top_half[i] + ' ' * (len(bottom_half) - i)
        diamond.append(row)
    for i in range(len(bottom_half) - 1, -1, -1):
        row = ' ' * (len(bottom_half) - i) + bottom_half[i] + ' ' * (i * 2) + bottom_half[i] + ' ' * (len(bottom_half) - i)
        diamond.append(row)
    return diamond