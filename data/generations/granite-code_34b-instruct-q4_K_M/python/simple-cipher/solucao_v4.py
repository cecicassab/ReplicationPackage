class Cipher:
    def __init__(self, key=None):
        if key is None:
            import string
            import secrets
            key = ''.join(secrets.choice(string.ascii_lowercase) for _ in range(100))
        self.key = key

    def encode(self, text):
        return self._apply_shift(text, 1)

    def decode(self, text):
        return self._apply_shift(text, -1)

    def _apply_shift(self, text, shift):
        result = []
        for i, c in enumerate(text):
            if c.isalpha():
                key_index = i % len(self.key)
                shift_amount = ord(self.key[key_index]) - ord('a')
                new_char_code = ord(c) + shift * shift_amount
                new_char_code %= 26  # wrap around if necessary
                new_char = chr(new_char_code + ord('a'))
                result.append(new_char)
            else:
                result.append(c)
        return ''.join(result)