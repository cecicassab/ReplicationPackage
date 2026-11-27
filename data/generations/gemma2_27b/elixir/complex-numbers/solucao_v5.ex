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
  def mul(a, b) when is_number(a) and is_tuple(b) do
    {real(b) * a, imaginary(b) * a}
  end
  def mul(a, b) when is_tuple(a) and is_number(b) do
    {real(a) * b, imaginary(a) * b}
  end
  def mul(a, b) when is_tuple(a) and is_tuple(b) do
    {real(a) * real(b) - imaginary(a) * imaginary(b), real(a) * imaginary(b) + imaginary(a) * real(b)}
  end

  @doc """
  Add two complex numbers, or a real and a complex number
  """
  @spec add(a :: complex | number, b :: complex | number) :: complex
  def add(a, b) when is_number(a) and is_tuple(b) do
    {real(b) + a, imaginary(b)}
  end
  def add(a, b) when is_tuple(a) and is_number(b) do
    {real(a) + b, imaginary(a)}
  end
  def add(a, b) when is_tuple(a) and is_tuple(b) do
    {real(a) + real(b), imaginary(a) + imaginary(b)}
  end

  @doc """
  Subtract two complex numbers, or a real and a complex number
  """
  @spec sub(a :: complex | number, b :: complex | number) :: complex
  def sub(a, b) when is_number(a) and is_tuple(b) do
    {real(b) - a, imaginary(b)}
  end
  def sub(a, b) when is_tuple(a) and is_number(b) do
    {real(a) - b, imaginary(a)}
  end
  def sub(a, b) when is_tuple(a) and is_tuple(b) do
    {real(a) - real(b), imaginary(a) - imaginary(b)}
  end

  @doc """
  Divide two complex numbers, or a real and a complex number
  """
  @spec div(a :: complex | number, b :: complex | number) :: complex
  def div(a, b) do
    a_real = real(a)
    a_imag = imaginary(a)
    b_real = real(b)
    b_imag = imaginary(b)
    
    denominator = b_real**2 + b_imag**2
    
    {(a_real * b_real + a_imag * b_imag) / denominator, (a_imag * b_real - a_real * b_imag) / denominator}
  end

  @doc """
  Absolute value of a complex number
  """
  @spec abs(a :: complex) :: number
  def abs(a) do
    :math.sqrt(real(a)**2 + imaginary(a)**2)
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
    real_part = :math.exp(real(a)) * :math.cos(imaginary(a))
    imag_part = :math.exp(real(a)) * :math.sin(imaginary(a))
    {real_part, imag_part}
  end
end