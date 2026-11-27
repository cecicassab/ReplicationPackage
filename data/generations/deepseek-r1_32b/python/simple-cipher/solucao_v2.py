import random

class Cipher:
    def __init__(self, key=None):
        if key is None:
            self.key = ''.join(random.choice('abcdefghijklmnopqrstuvwxyz') for _ in range(100))
        else:
            self.key = key.lower()

    def encode(self, text):
        result = []
        key_len = len(self.key)
        for i, c in enumerate(text):
            if c.islower():
                key_char = self.key[i % key_len]
                shift = ord(key_char) - ord('a')
                original = ord(c) - ord('a')
                new = (original + shift) % 26
                result.append(chr(new + ord('a')))
            else:
                result.append(c)
        return ''.join(result)

    def decode(self, text):
        result = []
        key_len = len(self.key)
        for i, c in enumerate(text):
            if c.islower():
                key_char = self.key[i % key_len]
                shift = ord(key_char) - ord('a')
                original = ord(c) - ord('a')
                new = (original - shift) % 26
                result.append(chr(new + ord('a')))
            else:
                result.append(c)
        return ''.join(result)