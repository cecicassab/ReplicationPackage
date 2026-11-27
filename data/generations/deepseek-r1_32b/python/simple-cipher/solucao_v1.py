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
            if c.isalpha():
                key_char = self.key[i % key_len]
                shift = ord(key_char) - ord('a')
                base = ord('a') if c.islower() else ord('A')
                original_pos = ord(c) - base
                new_pos = (original_pos + shift) % 26
                new_char = chr(base + new_pos)
                result.append(new_char)
            else:
                result.append(c)
        return ''.join(result)

    def decode(self, text):
        result = []
        key_len = len(self.key)
        for i, c in enumerate(text):
            if c.isalpha():
                key_char = self.key[i % key_len]
                shift = ord(key_char) - ord('a')
                base = ord('a') if c.islower() else ord('A')
                original_pos = ord(c) - base
                new_pos = (original_pos - shift) % 26
                new_char = chr(base + new_pos)
                result.append(new_char)
            else:
                result.append(c)
        return ''.join(result)