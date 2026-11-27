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
    cond do
      is_number(a) -> mul({a, 0}, b)
      is_number(b) -> mul(a, {b, 0})
      true ->
        {a_r, a_i} = a
        {b_r, b_i} = b
        {a_r * b_r - a_i * b_i, a_r * b_i + a_i * b_r}
    end
  end

  @doc """
  Add two complex numbers, or a real and a complex number
  """
  @spec add(a :: complex | number, b :: complex | number) :: complex
  def add(a, b) do
    cond do
      is_number(a) -> add({a, 0}, b)
      is_number(b) -> add(a, {b, 0})
      true ->
        {a_r, a_i} = a
        {b_r, b_i} = b
        {a_r + b_r, a_i + b_i}
    end
  end

  @doc """
  Subtract two complex numbers, or a real and a complex number
  """
  @spec sub(a :: complex | number, b :: complex | number) :: complex
  def sub(a, b) do
    cond do
      is_number(a) -> sub({a, 0}, b)
      is_number(b) -> sub(a, {b, 0})
      true ->
        {a_r, a_i} = a
        {b_r, b_i} = b
        {a_r - b_r, a_i - b_i}
    end
  end

  @doc """
  Divide two complex numbers, or a real and a complex number
  """
  @spec div(a :: complex | number, b :: complex | number) :: complex
  def div(a, b) do
    cond do
      is_number(a) -> div({a, 0}, b)
      is_number(b) -> div(a, {b, 0})
      true ->
        {a_r, a_i} = a
        {b_r, b_i} = b
        denom = b_r * b_r + b_i * b_i
        {(a_r * b_r + a_i * b_i) / denom, (a_i * b_r - a_r * b_i) / denom}
    end
  end

  @doc """
  Absolute value of a complex number
  """
  @spec abs(a :: complex) :: number
  def abs(a) do
    {a_r, a_i} = a
    :math.sqrt(a_r * a_r + a_i * a_i)
  end

  @doc """
  Conjugate of a complex number
  """
  @spec conjugate(a :: complex) :: complex
  def conjugate(a) do
    {a_r, a_i} = a
    {a_r, -a_i}
  end

  @doc """
  Exponential of a complex number
  """
  @spec exp(a :: complex) :: complex
  def exp(a) do
    {a_r, a_i} = a
    real_part = :math.exp(a_r) * :math.cos(a_i)
    imaginary_part = :math.exp(a_r) * :math.sin(a_i)
    {real_part, imaginary_part}
  end
end