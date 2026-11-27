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
    encode_or_decode(plaintext, key, :encode)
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
    encode_or_decode(ciphertext, key, :decode)
  end

  @doc """
  Generate a random key of a given length. It should contain lowercase letters only.
  """
  def generate_key(length) do
    :crypto.strong_rand_bytes(length)
    |> Base.url_encode64()
    |> binary_part(0, length)
    |> String.downcase()
  end

  defp encode_or_decode(text, key, direction) do
    key = String.duplicate(key, div(String.length(text), String.length(key)) + 1)
    key = String.slice(key, 0, String.length(text))

    text
    |> String.to_charlist()
    |> Enum.map(&shift_char(&1, direction, key))
    |> List.to_string()
  end

  defp shift_char(char, direction, key) do
    if char in ?a..?z do
      shift = key |> String.to_charlist() |> Enum.at(0) - ?a
      shift_char(char, direction, shift)
    else
      char
    end
  end

  defp shift_char(char, :encode, shift) do
    (char - ?a + shift) rem 26 + ?a
  end

  defp shift_char(char, :decode, shift) do
    (char - ?a - shift) rem 26 + ?a
  end
end