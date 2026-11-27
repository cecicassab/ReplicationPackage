defmodule SimpleCipher do
  @doc """
  Given a `plaintext` and `key`, encode each character of the `plaintext` by
  shifting it by the corresponding letter in the alphabet shifted by the number
  of letters represented by the `key` character, repeating the `key` if it is
  shorter than the `plaintext`.
  """
  def encode(plaintext, key) do
    key_list = String.to_charlist(key)
    key_length = length(key_list)
    plaintext_chars = String.to_charlist(plaintext)
    ciphertext_chars = Enum.map_with_index(plaintext_chars, fn c, i ->
      if (c >= ?a and c <= ?z) or (c >= ?A and c <= ?Z) do
        c_lower = if c >= ?A, do: c + 32, else: c
        key_char = key_list |> Enum.at(i mod key_length)
        shift = key_char - ?a
        shifted = (c_lower - ?a + shift) mod 26
        shifted_char = shifted + ?a
        shifted_char
      else
        c
      end
    end)
    String.from_charlist(ciphertext_chars)
  end

  @doc """
  Given a `ciphertext` and `key`, decode each character of the `ciphertext` by
  finding the corresponding letter in the alphabet shifted by the number of
  letters represented by the `key` character, repeating the `key` if it is
  shorter than the `ciphertext`.
  """
  def decode(ciphertext, key) do
    key_list = String.to_charlist(key)
    key_length = length(key_list)
    ciphertext_chars = String.to_charlist(ciphertext)
    plaintext_chars = Enum.map_with_index(ciphertext_chars, fn c, i ->
      if (c >= ?a and c <= ?z) or (c >= ?A and c <= ?Z) do
        c_lower = if c >= ?A, do: c + 32, else: c
        key_char = key_list |> Enum.at(i mod key_length)
        shift = key_char - ?a
        shifted = (c_lower - ?a - shift) mod 26
        shifted_char = shifted + ?a
        shifted_char
      else
        c
      end
    end)
    String.from_charlist(plaintext_chars)
  end

  @doc """
  Generate a random key of a given length. It should contain lowercase letters only.
  """
  def generate_key(length) do
    Enum.map(1..length, fn _ ->
      shift = :random.uniform(26) |> floor
      <<shift + ?a>>
    end) |> Enum.join()
  end
end