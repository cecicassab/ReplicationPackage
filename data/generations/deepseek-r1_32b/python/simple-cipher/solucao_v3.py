import random

class Cipher:
    def __init__(self, key=None):
        if key is None:
            self.key = ''.join(random.choices('abcdefghijklmnopqrstuvwxyz', k=100))
        else:
            self.key = key.lower()

    def encode(self, text):
        key_len = len(self.key)
        result = []
        for i, c in enumerate(text):
            if c.isalpha():
                key_char = self.key[i % key_len]
                shift = ord(key_char) - ord('a')
                base = ord('a') if c.islower() else ord('A')
                shifted = (ord(c) - base + shift) % 26
                new_char = chr(base + shifted)
                result.append(new_char)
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
                base = ord('a') if c.islower() else ord('A')
                shifted = (ord(c) - base - shift) % 26
                new_char = chr(base + shifted)
                result.append(new_char)
            else:
                result.append(c)
        return ''.join(result)