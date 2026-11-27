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
    if is_number(a) do
      {a * real(b), a * imaginary(b)}
    else
      if is_number(b) do
        {real(a) * b, imaginary(a) * b}
      else
        {real(a) * real(b) - imaginary(a) * imaginary(b), real(a) * imaginary(b) + imaginary(a) * real(b)}
      end
    end
  end

  @doc """
  Add two complex numbers, or a real and a complex number
  """
  @spec add(a :: complex | number, b :: complex | number) :: complex
  def add(a, b) do
    if is_number(a) do
      {a + real(b), imaginary(b)}
    else
      if is_number(b) do
        {real(a) + b, imaginary(a)}
      else
        {real(a) + real(b), imaginary(a) + imaginary(b)}
      end
    end
  end

  @doc """
  Subtract two complex numbers, or a real and a complex number
  """
  @spec sub(a :: complex | number, b :: complex | number) :: complex
  def sub(a, b) do
    if is_number(a) do
      {a - real(b), -imaginary(b)}
    else
      if is_number(b) do
        {real(a) - b, imaginary(a)}
      else
        {real(a) - real(b), imaginary(a) - imaginary(b)}
      end
    end
  end

  @doc """
  Divide two complex numbers, or a real and a complex number
  """
  @spec div(a :: complex | number, b :: complex | number) :: complex
  def div(a, b) do
    if is_number(a) do
      {a / real(b), 0}
    else
      if is_number(b) do
        {real(a) / b, imaginary(a) / b}
      else
        a_real = real(a)
        a_imag = imaginary(a)
        b_real = real(b)
        b_imag = imaginary(b)
        denom = b_real**2 + b_imag**2
        {(a_real * b_real + a_imag * b_imag) / denom, (a_imag * b_real - a_real * b_imag) / denom}
      end
    end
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