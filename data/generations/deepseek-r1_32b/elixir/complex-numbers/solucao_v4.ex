defmodule ComplexNumbers do
  @typedoc """
  In this module, complex numbers are represented as a tuple-pair containing the real and
  imaginary parts.
  For example, the real number `1` is `{1, 0}`, the imaginary number `i` is `{0, 1}` and
  the complex number `4+3i` is `{4, 3}'.
  """
  @type complex :: {number, number}

  @doc """
  Return the real part of a complex number
  """
  @spec real(a :: complex) :: number
  def real(a) do
    elem(a, 0)
  end

  @doc """
  Return the imaginary part of a complex number
  """
  @spec imaginary(a :: complex) :: number
  def imaginary(a) do
    elem(a, 1)
  end

  @doc """
  Multiply two complex numbers, or a real and a complex number
  """
  @spec mul(a :: complex | number, b :: complex | number) :: complex
  def mul(a, b) do
    a = if is_tuple(a), do: a, else: {a, 0}
    b = if is_tuple(b), do: b, else: {b, 0}
    a_real = real(a)
    a_imag = imaginary(a)
    b_real = real(b)
    b_imag = imaginary(b)
    real_part = a_real * b_real - a_imag * b_imag
    imag_part = a_imag * b_real + a_real * b_imag
    {real_part, imag_part}
  end

  @doc """
  Add two complex numbers, or a real and a complex number
  """
  @spec add(a :: complex | number, b :: complex | number) :: complex
  def add(a, b) do
    a = if is_tuple(a), do: a, else: {a, 0}
    b = if is_tuple(b), do: b, else: {b, 0}
    real_part = real(a) + real(b)
    imag_part = imaginary(a) + imaginary(b)
    {real_part, imag_part}
  end

  @doc """
  Subtract two complex numbers, or a real and a complex number
  """
  @spec sub(a :: complex | number, b :: complex | number) :: complex
  def sub(a, b) do
    a = if is_tuple(a), do: a, else: {a, 0}
    b = if is_tuple(b), do: b, else: {b, 0}
    real_part = real(a) - real(b)
    imag_part = imaginary(a) - imaginary(b)
    {real_part, imag_part}
  end

  @doc """
  Divide two complex numbers, or a real and a complex number
  """
  @spec div(a :: complex | number, b :: complex | number) :: complex
  def div(a, b) do
    a = if is_tuple(a), do: a, else: {a, 0}
    b = if is_tuple(b), do: b, else: {b, 0}
    c = real(b)
    d = imaginary(b)
    denominator = c * c + d * d
    a_real = real(a)
    a_imag = imaginary(a)
    real_part = (a_real * c + a_imag * d) / denominator
    imag_part = (a_imag * c - a_real * d) / denominator
    {real_part, imag_part}
  end

  @doc """
  Absolute value of a complex number
  """
  @spec abs(a :: complex) :: number
  def abs(a) do
    a_real = real(a)
    a_imag = imaginary(a)
    :math.sqrt(a_real * a_real + a_imag * a_imag)
  end

  @doc """
  Conjugate of a complex number
  """
  @spec conjugate(a :: complex) :: complex
  def conjugate(a) do
    {real(a), -imaginary(a)}
  end

  @doc """
  Exponential of a complex number
  """
  @spec exp(a :: complex) :: complex
  def exp(a) do
    a_real = real(a)
    a_imag = imaginary(a)
    e_a = :math.exp(a_real)
    cos_b = :math.cos(a_imag)
    sin_b = :math.sin(a_imag)
    real_part = e_a * cos_b
    imag_part = e_a * sin_b
    {real_part, imag_part}
  end
end