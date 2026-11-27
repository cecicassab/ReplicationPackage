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
  def real(a), do: elem(a, 0)

  @doc """
  Return the imaginary part of a complex number
  """
  @spec imaginary(a :: complex) :: number
  def imaginary(a), do: elem(a, 1)

  @doc """
  Multiply two complex numbers, or a real and a complex number
  """
  @spec mul(a :: complex | number, b :: complex | number) :: complex
  def mul({a, b}, {c, d}), do: {a * c - b * d, a * d + b * c}
  def mul(a, {c, d}) when is_number(a), do: {a * c, a * d}
  def mul({a, b}, d) when is_number(d), do: {a * d, b * d}

  @doc """
  Add two complex numbers, or a real and a complex number
  """
  @spec add(a :: complex | number, b :: complex | number) :: complex
  def add({a, b}, {c, d}), do: {a + c, b + d}
  def add(a, {c, d}) when is_number(a), do: {a + c, d}
  def add({a, b}, d) when is_number(d), do: {a + d, b}

  @doc """
  Subtract two complex numbers, or a real and a complex number
  """
  @spec sub(a :: complex | number, b :: complex | number) :: complex
  def sub({a, b}, {c, d}), do: {a - c, b - d}
  def sub(a, {c, d}) when is_number(a), do: {a - c, -d}
  def sub({a, b}, d) when is_number(d), do: {a - d, b}

  @doc """
  Divide two complex numbers, or a real and a complex number
  """
  @spec div(a :: complex | number, b :: complex | number) :: complex
  def div({a, b}, {c, d}) do
    denominator = c * c + d * d
    { (a * c + b * d) / denominator, (b * c - a * d) / denominator }
  end
  def div(a, {c, d}) when is_number(a), do: div({a, 0}, {c, d})
  def div({a, b}, d) when is_number(d), do: {a / d, b / d}

  @doc """
  Absolute value of a complex number
  """
  @spec abs(a :: complex) :: number
  def abs({a, b}), do: :math.sqrt(a * a + b * b)

  @doc """
  Conjugate of a complex number
  """
  @spec conjugate(a :: complex) :: complex
  def conjugate({a, b}), do: {a, -b}

  @doc """
  Exponential of a complex number
  """
  @spec exp(a :: complex) :: complex
  def exp({a, b}) do
    real_part = :math.exp(a) * :math.cos(b)
    imag_part = :math.exp(a) * :math.sin(b)
    {real_part, imag_part}
  end
end