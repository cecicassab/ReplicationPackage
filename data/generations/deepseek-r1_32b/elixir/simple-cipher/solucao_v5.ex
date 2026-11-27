defmodule SimpleCipher do
  @doc """
  Given a `plaintext` and `key`, encode each character of the `plaintext` by
  shifting it by the corresponding letter in the alphabet shifted by the number
  of letters represented by the `key` character, repeating the `key` if it is
  shorter than the `plaintext`.
  """
  def encode(plaintext, key) do
    key_list = String.to_char_list(key)
    key_length = length(key_list)
    plaintext_list = String.to_char_list(plaintext)
    plaintext_length = length(plaintext_list)

    key_stream = for i <- 0..(plaintext_length - 1) do
      key_char = key_list[rem(i, key_length)]
      shift = key_char - ?a
      shift
    end

    ciphertext_list = Enum.zip(plaintext_list, key_stream) |>
      Enum.map(fn {p_char, shift} ->
        p = p_char - ?a
        shifted = (p + shift) % 26
        shifted_char = shifted + ?a
        shifted_char
      end)

    List.to_string(ciphertext_list)
  end

  @doc """
  Given a `ciphertext` and `key`, decode each character of the `ciphertext` by
  finding the corresponding letter in the alphabet shifted by the number of
  letters represented by the `key` character, repeating the `key` if it is
  shorter than the `ciphertext`.
  """
  def decode(ciphertext, key) do
    key_list = String.to_char_list(key)
    key_length = length(key_list)
    ciphertext_list = String.to_char_list(ciphertext)
    ciphertext_length = length(ciphertext_list)

    key_stream = for i <- 0..(ciphertext_length - 1) do
      key_char = key_list[rem(i, key_length)]
      shift = key_char - ?a
      shift
    end

    plaintext_list = Enum.zip(ciphertext_list, key_stream) |>
      Enum.map(fn {c_char, shift} ->
        c = c_char - ?a
        shifted = (c - shift) % 26
        shifted_char = shifted + ?a
        shifted_char
      end)

    List.to_string(plaintext_list)
  end

  @doc """
  Generate a random key of a given length. It should contain lowercase letters only.
  """
  def generate_key(length) do
    key_list = Enum.map(1..length, fn _ ->
      <<byte>> = :crypto.strong_rand_bytes(1)
      shift = byte % 26
      shift + ?a
    end)
    List.to_string(key_list)
  end
end