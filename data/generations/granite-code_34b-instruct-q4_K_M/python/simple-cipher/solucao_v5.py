class Cipher:
    def __init__(self, key=None):
        if key is None:
            import secrets
            key = ''.join(secrets.choice('abcdefghijklmnopqrstuvwxyz') for _ in range(100))
        self.key = key

    def encode(self, text):
        return self._apply_shift(text, self._shift_amounts(len(text)))

    def decode(self, text):
        return self._apply_shift(text, self._shift_amounts(len(text), reverse=True))

    def _shift_amounts(self, length, reverse=False):
        key_length = len(self.key)
        amounts = [ord(self.key[i % key_length]) - ord('a') for i in range(length)]
        if reverse:
            amounts = [-amount for amount in amounts]
        return amounts

    def _apply_shift(self, text, amounts):
        result = ''
        for i, char in enumerate(text):
            if char.isalpha():
                shift = amounts[i]
                new_char = chr((ord(char) - ord('a' if char.islower() else 'A') + shift) % 26 + ord('a' if char.islower() else 'A'))
                result += new_char
            else:
                result += char
        return result