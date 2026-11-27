import random
import string

class Cipher:
    def __init__(self, key=None):
        if key is None:
            self.key = ''.join(random.choices(string.ascii_lowercase, k=100))
        else:
            self.key = key

    def encode(self, text):
        encoded_text = []
        key_length = len(self.key)
        for i, char in enumerate(text):
            if char.isalpha():
                shift = ord(self.key[i % key_length]) - ord('a')
                if char.islower():
                    encoded_text.append(chr((ord(char) - ord('a') + shift) % 26 + ord('a')))
                else:
                    encoded_text.append(chr((ord(char) - ord('A') + shift) % 26 + ord('A')))
            else:
                encoded_text.append(char)
        return ''.join(encoded_text)

    def decode(self, text):
        decoded_text = []
        key_length = len(self.key)
        for i, char in enumerate(text):
            if char.isalpha():
                shift = ord(self.key[i % key_length]) - ord('a')
                if char.islower():
                    decoded_text.append(chr((ord(char) - ord('a') - shift) % 26 + ord('a')))
                else:
                    decoded_text.append(chr((ord(char) - ord('A') - shift) % 26 + ord('A')))
            else:
                decoded_text.append(char)
        return ''.join(decoded_text)