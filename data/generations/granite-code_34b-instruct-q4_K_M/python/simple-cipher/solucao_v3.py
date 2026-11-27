class Cipher:
    def __init__(self, key=None):
        if key is None:
            import string
            import random
            key = ''.join(random.choices(string.ascii_lowercase, k=100))
        self.key = key

    def encode(self, text):
        return self._shift(text, self.key)

    def decode(self, text):
        return self._shift(text, self.key[::-1])

    def _shift(self, text, key):
        result = []
        for i, char in enumerate(text):
            if char.isalpha():
                key_char = key[i % len(key)]
                shift = ord(key_char) - ord('a')
                if char.islower():
                    result.append(chr((ord(char) - ord('a') + shift) % 26 + ord('a')))
                else:
                    result.append(chr((ord(char) - ord('A') + shift) % 26 + ord('A')))
            else:
                result.append(char)
        return ''.join(result)