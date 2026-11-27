class Cipher:
    def __init__(self, key=None):
        if key is None:
            import string
            import random
            key = ''.join(random.choice(string.ascii_lowercase) for _ in range(100))
        self.key = key

    def encode(self, text):
        return self._apply_shift(text, 1)

    def decode(self, text):
        return self._apply_shift(text, -1)

    def _apply_shift(self, text, shift):
        result = []
        key_index = 0
        for char in text:
            if char.isalpha():
                shift_amount = ord(self.key[key_index]) - ord('a')
                new_char = chr((ord(char) - ord('a' if char.islower() else 'A') + shift * shift_amount) % 26 + ord('a' if char.islower() else 'A'))
                result.append(new_char)
                key_index = (key_index + 1) % len(self.key)
            else:
                result.append(char)
        return ''.join(result)