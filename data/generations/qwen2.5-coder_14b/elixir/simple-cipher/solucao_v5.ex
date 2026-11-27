defmodule SimpleCipher do
  @doc """
  Given a `plaintext` and `key`, encode each character of the `plaintext` by
  shifting it by the corresponding letter in the alphabet shifted by the number
  of letters represented by the `key` character, repeating the `key` if it is
  shorter than the `plaintext`.
  """
  def encode(plaintext, key) do
    key = String.to_charlist(key)
    plaintext
    |> String.to_charlist()
    |> Enum.zip(Stream.cycle(key))
    |> Enum.map(&shift_char/1)
    |> List.to_string()
  end

  @doc """
  Given a `ciphertext` and `key`, decode each character of the `ciphertext` by
  finding the corresponding letter in the alphabet shifted by the number of
  letters represented by the `key` character, repeating the `key` if it is
  shorter than the `ciphertext`.
  """
  def decode(ciphertext, key) do
    key = String.to_charlist(key)
    ciphertext
    |> String.to_charlist()
    |> Enum.zip(Stream.cycle(key))
    |> Enum.map(&unshift_char/1)
    |> List.to_string()
  end

  @doc """
  Generate a random key of a given length. It should contain lowercase letters only.
  """
  def generate_key(length) do
    :crypto.strong_rand_bytes(length)
    |> Enum.map(&rem(&1, 26))
    |> Enum.map(&(&1 + ?a))
    |> List.to_string()
  end

  defp shift_char({char, key_char}) do
    shift = rem(key_char - ?a, 26)
    rem(char - ?a + shift, 26) + ?a
  end

  defp unshift_char({char, key_char}) do
    shift = rem(key_char - ?a, 26)
    rem(char - ?a - shift + 26, 26) + ?a
  end
end