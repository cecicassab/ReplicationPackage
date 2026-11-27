defmodule SimpleCipher do
  @doc """
  Given a `plaintext` and `key`, encode each character of the `plaintext` by
  shifting it by the corresponding letter in the alphabet shifted by the number
  of letters represented by the `key` character, repeating the `key` if it is
  shorter than the `plaintext`.

  For example, for the letter 'd', the alphabet is rotated to become:

  defghijklmnopqrstuvwxyzabc

  You would encode the `plaintext` by taking the current letter and mapping it
  to the letter in the same position in this rotated alphabet.

  abcdefghijklmnopqrstuvwxyz
  defghijklmnopqrstuvwxyzabc

  "a" becomes "d", "t" becomes "w", etc...

  Each letter in the `plaintext` will be encoded with the alphabet of the `key`
  character in the same position. If the `key` is shorter than the `plaintext`,
  repeat the `key`.

  Example:

  plaintext = "testing"
  key = "abc"

  The key should repeat to become the same length as the text, becoming
  "abcabca". If the key is longer than the text, only use as many letters of it
  as are necessary.
  """
  def encode(plaintext, key) do
    plaintext
    |> String.to_charlist()
    |> Enum.zip(String.to_charlist(key) ++ String.to_charlist(key) |> Enum.take(length(plaintext) - length(key)))
    |> Enum.map(fn {plain_char, key_char} ->
      shift = key_char - ?a
      shifted_char = (plain_char - ?a + shift) rem 26 + ?a
      shifted_char
    end)
    |> List.to_string()
  end

  @doc """
  Given a `ciphertext` and `key`, decode each character of the `ciphertext` by
  finding the corresponding letter in the alphabet shifted by the number of
  letters represented by the `key` character, repeating the `key` if it is
  shorter than the `ciphertext`.

  The same rules for key length and shifted alphabets apply as in `encode/2`,
  but you will go the opposite way, so "d" becomes "a", "w" becomes "t",
  etc..., depending on how much you shift the alphabet.
  """
  def decode(ciphertext, key) do
    ciphertext
    |> String.to_charlist()
    |> Enum.zip(String.to_charlist(key) ++ String.to_charlist(key) |> Enum.take(length(ciphertext) - length(key)))
    |> Enum.map(fn {cipher_char, key_char} ->
      shift = key_char - ?a
      shifted_char = (cipher_char - ?a - shift) rem 26 + ?a
      shifted_char
    end)
    |> List.to_string()
  end

  @doc """
  Generate a random key of a given length. It should contain lowercase letters only.
  """
  def generate_key(length) do
    :crypto.strong_rand_bytes(length)
    |> Enum.map(&(&1 + 97))
    |> Enum.map(&Integer.to_char(&1))
    |> List.to_string()
  end
end