import random

class Cipher:
    def __init__(self, key=None):
        if key is None:
            self.key = ''.join(random.choice('abcdefghijklmnopqrstuvwxyz') for _ in range(100))
        else:
            self.key = key.lower()
            if not self.key:
                self.key = ''.join(random.choice('abcdefghijklmnopqrstuvwxyz') for _ in range(100))

    def encode(self, text):
        key_len = len(self.key)
        result = []
        for i, c in enumerate(text):
            if c.isalpha():
                key_char = self.key[i % key_len]
                shift = ord(key_char) - ord('a')
                is_upper = c.isupper()
                base = ord('A') if is_upper else ord('a')
                shifted = (ord(c) - base + shift) % 26
                new_c = chr(shifted + base)
                result.append(new_c)
            else:
                result.append(c)
        return ''.join(result)

    def decode(self, text):
        key_len = len(self.key)
        result = []
        for i, c in enumerate(text):
            if c.isalpha():
                key_char = self.key[i % key_len]
                shift = ord(key_char) - ord('a')
                is_upper = c.isupper()
                base = ord('A') if is_upper else ord('a')
                shifted = (ord(c) - base - shift) % 26
                new_c = chr(shifted + base)
                result.append(new_c)
            else:
                result.append(c)
        return ''.join(result)