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
    a1 = elem(a, 0)
    a2 = elem(a, 1)
    b1 = elem(b, 0)
    b2 = elem(b, 1)
    real_part = a1 * b1 - a2 * b2
    imag_part = a1 * b2 + a2 * b1
    {real_part, imag_part}
  end

  @doc """
  Add two complex numbers, or a real and a complex number
  """
  @spec add(a :: complex | number, b :: complex | number) :: complex
  def add(a, b) do
    a = if is_tuple(a), do: a, else: {a, 0}
    b = if is_tuple(b), do: b, else: {b, 0}
    a1 = elem(a, 0)
    a2 = elem(a, 1)
    b1 = elem(b, 0)
    b2 = elem(b, 1)
    {a1 + b1, a2 + b2}
  end

  @doc """
  Subtract two complex numbers, or a real and a complex number
  """
  @spec sub(a :: complex | number, b :: complex | number) :: complex
  def sub(a, b) do
    a = if is_tuple(a), do: a, else: {a, 0}
    b = if is_tuple(b), do: b, else: {b, 0}
    a1 = elem(a, 0)
    a2 = elem(a, 1)
    b1 = elem(b, 0)
    b2 = elem(b, 1)
    {a1 - b1, a2 - b2}
  end

  @doc """
  Divide two complex numbers, or a real and a complex number
  """
  @spec div(a :: complex | number, b :: complex | number) :: complex
  def div(a, b) do
    a = if is_tuple(a), do: a, else: {a, 0}
    b = if is_tuple(b), do: b, else: {b, 0}
    a1 = elem(a, 0)
    a2 = elem(a, 1)
    b1 = elem(b, 0)
    b2 = elem(b, 1)
    denominator = b1 * b1 + b2 * b2
    real_part = (a1 * b1 + a2 * b2) / denominator
    imag_part = (a2 * b1 - a1 * b2) / denominator
    {real_part, imag_part}
  end

  @doc """
  Absolute value of a complex number
  """
  @spec abs(a :: complex) :: number
  def abs(a) do
    a1 = elem(a, 0)
    a2 = elem(a, 1)
    sum_squares = a1 * a1 + a2 * a2
    :math.sqrt(sum_squares)
  end

  @doc """
  Conjugate of a complex number
  """
  @spec conjugate(a :: complex) :: complex
  def conjugate(a) do
    a1 = elem(a, 0)
    a2 = elem(a, 1)
    {a1, -a2}
  end

  @doc """
  Exponential of a complex number
  """
  @spec exp(a :: complex) :: complex
  def exp(a) do
    a1 = elem(a, 0)
    a2 = elem(a, 1)
    e_a = :math.exp(a1)
    cos_b = :math.cos(a2)
    sin_b = :math.sin(a2)
    real_part = e_a * cos_b
    imag_part = e_a * sin_b
    {real_part, imag_part}
  end
end