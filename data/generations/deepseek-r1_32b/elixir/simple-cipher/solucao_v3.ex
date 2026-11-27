defmodule SimpleCipher do
  @doc """
  Given a `plaintext` and `key`, encode each character of the `plaintext` by
  shifting it by the corresponding letter in the alphabet shifted by the number
  of letters represented by the `key` character, repeating the `key` if it is
  shorter than the `plaintext`.
  """
  def encode(plaintext, key) do
    key = if key == "", do: generate_key(100), else: String.downcase(key)
    key_length = String.length(key)
    plaintext_length = String.length(plaintext)
    Enum.reduce(0..(plaintext_length - 1), "", fn i, acc ->
      plaintext_char = String.at(plaintext, i)
      if plaintext_char >= 'a' and plaintext_char <= 'z' do
        key_index = rem(i, key_length)
        key_char = String.at(key, key_index)
        shift = key_char - 'a'
        plain_pos = plaintext_char - 'a'
        cipher_pos = rem(plain_pos + shift, 26)
        cipher_char = 'a' + cipher_pos
        acc <> <<cipher_char>>
      else
        acc <> <<plaintext_char>>
      end
    end)
  end

  @doc """
  Given a `ciphertext` and `key`, decode each character of the `ciphertext` by
  finding the corresponding letter in the alphabet shifted by the number of
  letters represented by the `key` character, repeating the `key` if it is
  shorter than the `ciphertext`.
  """
  def decode(ciphertext, key) do
    key = if key == "", do: generate_key(100), else: String.downcase(key)
    key_length = String.length(key)
    ciphertext_length = String.length(ciphertext)
    Enum.reduce(0..(ciphertext_length - 1), "", fn i, acc ->
      ciphertext_char = String.at(ciphertext, i)
      if ciphertext_char >= 'a' and ciphertext_char <= 'z' do
        key_index = rem(i, key_length)
        key_char = String.at(key, key_index)
        shift = key_char - 'a'
        cipher_pos = ciphertext_char - 'a'
        plain_pos = rem(cipher_pos - shift, 26)
        plain_char = 'a' + plain_pos
        acc <> <<plain_char>>
      else
        acc <> <<ciphertext_char>>
      end
    end)
  end

  @doc """
  Generate a random key of a given length. It should contain lowercase letters only.
  """
  def generate_key(length) do
    :random.seed(:os.system_time(:second))
    key_chars = Enum.map(0..length - 1, fn _ ->
      shift = :random.uniform(26) - 1
      <<97 + shift>>
    end)
    Enum.join(key_chars)
  end
end