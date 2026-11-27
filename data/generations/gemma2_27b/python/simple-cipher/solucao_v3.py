import random

class Cipher:
    def __init__(self, key=None):
        if key is None:
            self.key = ''.join(random.choice('abcdefghijklmnopqrstuvwxyz') for _ in range(100))
        else:
            self.key = key.lower()

    def encode(self, text):
        encoded_text = ''
        for i, char in enumerate(text):
            if char.isalpha():
                shift = ord(self.key[i % len(self.key)]) - ord('a')
                if char.islower():
                    encoded_text += chr((ord(char) - ord('a') + shift) % 26 + ord('a'))
                else:
                    encoded_text += chr((ord(char) - ord('A') + shift) % 26 + ord('A'))
            else:
                encoded_text += char
        return encoded_text

    def decode(self, text):
        decoded_text = ''
        for i, char in enumerate(text):
            if char.isalpha():
                shift = ord(self.key[i % len(self.key)]) - ord('a')
                if char.islower():
                    decoded_text += chr((ord(char) - ord('a') - shift) % 26 + ord('a'))
                else:
                    decoded_text += chr((ord(char) - ord('A') - shift) % 26 + ord('A'))
            else:
                decoded_text += char
        return decoded_text