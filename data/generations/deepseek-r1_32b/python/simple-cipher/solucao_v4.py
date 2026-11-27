import random

class Cipher:
    def __init__(self, key=None):
        if key is None:
            self.key = ''.join(random.choices('abcdefghijklmnopqrstuvwxyz', k=100))
        else:
            processed_key = ''.join([c.lower() for c in key if c.isalpha()])
            if not processed_key:
                self.key = ''.join(random.choices('abcdefghijklmnopqrstuvwxyz', k=100))
            else:
                self.key = processed_key

    def encode(self, text):
        result = []
        key_len = len(self.key)
        for i, c in enumerate(text):
            if c.islower() and c.isalpha():
                key_char = self.key[i % key_len]
                shift = ord(key_char) - ord('a')
                shifted = (ord(c) - ord('a') + shift) % 26
                result.append(chr(shifted + ord('a')))
            else:
                result.append(c)
        return ''.join(result)

    def decode(self, text):
        result = []
        key_len = len(self.key)
        for i, c in enumerate(text):
            if c.islower() and c.isalpha():
                key_char = self.key[i % key_len]
                shift = ord(key_char) - ord('a')
                shifted = (ord(c) - ord('a') - shift) % 26
                result.append(chr(shifted + ord('a')))
            else:
                result.append(c)
        return ''.join(result)