def rows(letter):
    n = ord(letter) - ord('A') + 1
    size = 2 * n - 1
    middle = (size - 1) // 2
    result = []
    for i in range(size):
        d = abs(i - middle)
        current_letter = chr(ord('A') + (middle - d))
        row = [' '] * size
        if i == 0 or i == size - 1:
            row[middle] = current_letter
        else:
            left = middle - (middle - d)
            right = middle + (middle - d)
            row[left] = current_letter
            row[right] = current_letter
        result.append(''.join(row))
    return result