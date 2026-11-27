defmodule SimpleCipher do
  @doc """
  Given a `plaintext` and `key`, encode each character of the `plaintext` by
  shifting it by the corresponding letter in the alphabet shifted by the number
  of letters represented by the `key` character, repeating the `key` if it is
  shorter than the `plaintext`.
  """
  def encode(plaintext, key) do
    key = String.downcase(key)
    key_length = String.length(key)
    plaintext
    |> String.downcase()
    |> String.to_charlist()
    |> Enum.map(&shift_char(&1, rem(Enum.find_index(&1, fn _ -> true end), key_length), key))
    |> List.to_string()
  end

  @doc """
  Given a `ciphertext` and `key`, decode each character of the `ciphertext` by
  finding the corresponding letter in the alphabet shifted by the number of
  letters represented by the `key` character, repeating the `key` if it is
  shorter than the `ciphertext`.
  """
  def decode(ciphertext, key) do
    key = String.downcase(key)
    key_length = String.length(key)
    ciphertext
    |> String.downcase()
    |> String.to_charlist()
    |> Enum.map(&shift_char(&1, -rem(Enum.find_index(&1, fn _ -> true end), key_length), key))
    |> List.to_string()
  end

  @doc """
  Generate a random key of a given length. It should contain lowercase letters only.
  """
  def generate_key(length) do
    :crypto.strong_rand_bytes(length)
    |> Enum.map(&rem(&1, 26))
    |> Enum.map(&String.to_charlist([?a + &1]))
    |> List.flatten()
    |> List.to_string()
  end

  defp shift_char(char, shift, key) do
    key_char = String.at(key, rem(Enum.find_index(char, fn _ -> true end), String.length(key)))
    key_shift = rem(String.to_charlist(key_char) - String.to_charlist(?a), 26)
    new_char = rem(char - String.to_charlist(?a) + shift + key_shift, 26) + String.to_charlist(?a)
    <<new_char::utf8>>
  end
end