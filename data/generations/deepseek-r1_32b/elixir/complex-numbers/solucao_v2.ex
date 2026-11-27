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
    a_real = if is_tuple(a), do: real(a), else: a
    a_imag = if is_tuple(a), do: imaginary(a), else: 0
    b_real = if is_tuple(b), do: real(b), else: b
    b_imag = if is_tuple(b), do: imaginary(b), else: 0

    real_part = a_real * b_real - a_imag * b_imag
    imag_part = a_real * b_imag + a_imag * b_real
    {real_part, imag_part}
  end

  @doc """
  Add two complex numbers, or a real and a complex number
  """
  @spec add(a :: complex | number, b :: complex | number) :: complex
  def add(a, b) do
    a_real = if is_tuple(a), do: real(a), else: a
    a_imag = if is_tuple(a), do: imaginary(a), else: 0
    b_real = if is_tuple(b), do: real(b), else: b
    b_imag = if is_tuple(b), do: imaginary(b), else: 0

    real_part = a_real + b_real
    imag_part = a_imag + b_imag
    {real_part, imag_part}
  end

  @doc """
  Subtract two complex numbers, or a real and a complex number
  """
  @spec sub(a :: complex | number, b :: complex | number) :: complex
  def sub(a, b) do
    a_real = if is_tuple(a), do: real(a), else: a
    a_imag = if is_tuple(a), do: imaginary(a), else: 0
    b_real = if is_tuple(b), do: real(b), else: b
    b_imag = if is_tuple(b), do: imaginary(b), else: 0

    real_part = a_real - b_real
    imag_part = a_imag - b_imag
    {real_part, imag_part}
  end

  @doc """
  Divide two complex numbers, or a real and a complex number
  """
  @spec div(a :: complex | number, b :: complex | number) :: complex
  def div(a, b) do
    a_real = if is_tuple(a), do: real(a), else: a
    a_imag = if is_tuple(a), do: imaginary(a), else: 0
    b_real = if is_tuple(b), do: real(b), else: b
    b_imag = if is_tuple(b), do: imaginary(b), else: 0

    denominator = b_real * b_real + b_imag * b_imag
    numerator_real = a_real * b_real + a_imag * b_imag
    numerator_imag = a_imag * b_real - a_real * b_imag

    real_part = numerator_real / denominator
    imag_part = numerator_imag / denominator
    {real_part, imag_part}
  end

  @doc """
  Absolute value of a complex number
  """
  @spec abs(a :: complex) :: number
  def abs(a) do
    a_real = real(a)
    a_imag = imaginary(a)
    Math.sqrt(a_real * a_real + a_imag * a_imag)
  end

  @doc """
  Conjugate of a complex number
  """
  @spec conjugate(a :: complex) :: complex
  def conjugate(a) do
    a_real = real(a)
    a_imag = imaginary(a)
    {a_real, -a_imag}
  end

  @doc """
  Exponential of a complex number
  """
  @spec exp(a :: complex) :: complex
  def exp(a) do
    a_real = real(a)
    a_imag = imaginary(a)

    e_a = Math.exp(a_real)
    cos_b = Math.cos(a_imag)
    sin_b = Math.sin(a_imag)

    real_part = e_a * cos_b
    imag_part = e_a * sin_b
    {real_part, imag_part}
  end
end