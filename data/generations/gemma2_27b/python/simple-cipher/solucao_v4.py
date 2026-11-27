import random

class Cipher:
    def __init__(self, key=None):
        if key is None:
            self.key = ''.join(random.choice('abcdefghijklmnopqrstuvwxyz') for i in range(100))
        else:
            self.key = key.lower()

    def encode(self, text):
        encoded_text = ''
        key_len = len(self.key)
        for i, char in enumerate(text):
            if char.isalpha():
                shift = ord(self.key[i % key_len]) - ord('a')
                if char.islower():
                    encoded_char = chr((ord(char) - ord('a') + shift) % 26 + ord('a'))
                else:
                    encoded_char = chr((ord(char) - ord('A') + shift) % 26 + ord('A'))
            else:
                encoded_char = char
            encoded_text += encoded_char
        return encoded_text

    def decode(self, text):
        decoded_text = ''
        key_len = len(self.key)
        for i, char in enumerate(text):
            if char.isalpha():
                shift = ord(self.key[i % key_len]) - ord('a')
                if char.islower():
                    decoded_char = chr((ord(char) - ord('a') - shift) % 26 + ord('a'))
                else:
                    decoded_char = chr((ord(char) - ord('A') - shift) % 26 + ord('A'))
            else:
                decoded_char = char
            decoded_text += decoded_char
        return decoded_text