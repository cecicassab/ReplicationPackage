import random
import string

class Cipher:
    def __init__(self, key=None):
        if key is None:
            self.key = ''.join(random.choices(string.ascii_lowercase, k=100))
        else:
            self.key = key

    def encode(self, text):
        return self._shift(text, encode=True)

    def decode(self, text):
        return self._shift(text, encode=False)

    def _shift(self, text, encode=True):
        shifted_text = []
        key_length = len(self.key)
        
        for i, char in enumerate(text):
            if char.isalpha():
                shift = ord(self.key[i % key_length]) - ord('a')
                if not encode:
                    shift = -shift
                shifted_char = chr((ord(char) - ord('a') + shift) % 26 + ord('a'))
                shifted_text.append(shifted_char)
            else:
                shifted_text.append(char)
        
        return ''.join(shifted_text)