defmodule SimpleCipher do
  @doc """
  Given a `plaintext` and `key`, encode each character of the `plaintext` by
  shifting it by the corresponding letter in the alphabet shifted by the number
  of letters represented by the `key` character, repeating the `key` if it is
  shorter than the `plaintext`.
  """
  def encode(plaintext, key) do
    key = String.duplicate(key, div(String.length(plaintext), String.length(key)) + 1)
    plaintext
    |> String.to_charlist()
    |> Enum.zip(String.to_charlist(key))
    |> Enum.map(fn {p, k} -> rem(p - ?a + (k - ?a), 26) + ?a end)
    |> List.to_string()
  end

  @doc """
  Given a `ciphertext` and `key`, decode each character of the `ciphertext` by
  finding the corresponding letter in the alphabet shifted by the number of
  letters represented by the `key` character, repeating the `key` if it is
  shorter than the `ciphertext`.
  """
  def decode(ciphertext, key) do
    key = String.duplicate(key, div(String.length(ciphertext), String.length(key)) + 1)
    ciphertext
    |> String.to_charlist()
    |> Enum.zip(String.to_charlist(key))
    |> Enum.map(fn {c, k} -> rem(c - ?a - (k - ?a) + 26, 26) + ?a end)
    |> List.to_string()
  end

  @doc """
  Generate a random key of a given length. It should contain lowercase letters only.
  """
  def generate_key(length) do
    :crypto.strong_rand_bytes(length)
    |> Base.url_encode64()
    |> String.slice(0, length)
    |> String.downcase()
  end
end