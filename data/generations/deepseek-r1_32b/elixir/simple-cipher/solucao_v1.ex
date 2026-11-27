defmodule SimpleCipher do
  @doc """
  Given a `plaintext` and `key`, encode each character of the `plaintext` by
  shifting it by the corresponding letter in the alphabet shifted by the number
  of letters represented by the `key` character, repeating the `key` if it is
  shorter than the `plaintext`.
  """
  def encode(plaintext, key) do
    key_len = String.length(key)
    plaintext_len = String.length(plaintext)
    key_stream = for i <- 0..(plaintext_len - 1), do: String.at(key, rem(i, key_len))
    Enum.zip(String.to_charlist(plaintext), key_stream)
    |> Enum.map(fn {p, k} ->
      if p >= ?a and p <= ?z do
        p_val = p - ?a
        k_val = k - ?a
        shifted = (p_val + k_val) % 26
        shifted + ?a
      else
        p
      end
    end)
    |> List.to_string()
  end

  @doc """
  Given a `ciphertext` and `key`, decode each character of the `ciphertext` by
  finding the corresponding letter in the alphabet shifted by the number of
  letters represented by the `key` character, repeating the `key` if it is
  shorter than the `ciphertext`.
  """
  def decode(ciphertext, key) do
    key_len = String.length(key)
    ciphertext_len = String.length(ciphertext)
    key_stream = for i <- 0..(ciphertext_len - 1), do: String.at(key, rem(i, key_len))
    Enum.zip(String.to_charlist(ciphertext), key_stream)
    |> Enum.map(fn {c, k} ->
      if c >= ?a and c <= ?z do
        c_val = c - ?a
        k_val = k - ?a
        shifted = (c_val - k_val) % 26
        shifted + ?a
      else
        c
      end
    end)
    |> List.to_string()
  end

  @doc """
  Generate a random key of a given length. It should contain lowercase letters only.
  """
  def generate_key(length) do
    bytes = :crypto.random_bytes(length)
    list = :binary.bin_to_list(bytes)
    Enum.map(list, fn b ->
      (b % 26) + ?a
    end)
    |> List.to_string()
  end
end