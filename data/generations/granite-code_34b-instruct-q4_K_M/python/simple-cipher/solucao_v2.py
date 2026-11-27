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
        for i, c in enumerate(text):
            if c.isalpha():
                result.append(self._shift_char(c, key[i % len(key)]))
            else:
                result.append(c)
        return ''.join(result)

    def _shift_char(self, char, key_char):
        char_a = ord('a')
        key_char_index = ord(key_char) - char_a
        char_index = ord(char) - char_a
        new_char_index = (char_index + key_char_index) % 26
        return chr(new_char_index + char_a)