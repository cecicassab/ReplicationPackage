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
    a |> elem(0)
  end

  @doc """
  Return the imaginary part of a complex number
  """
  @spec imaginary(a :: complex) :: number
  def imaginary(a) do
    a |> elem(1)
  end

  @doc """
  Multiply two complex numbers, or a real and a complex number
  """
  @spec mul(a :: complex | number, b :: complex | number) :: complex
  def mul(a, b) do
    case {a, b} do
      {{a1, a2}, {b1, b2}} -> {a1 * b1 - a2 * b2, a1 * b2 + a2 * b1}
      {a, {b1, b2}} -> {a * b1, a * b2}
      {{a1, a2}, b} -> {a1 * b, a2 * b}
      {a, b} -> {a * b, 0}
    end
  end

  @doc """
  Add two complex numbers, or a real and a complex number
  """
  @spec add(a :: complex | number, b :: complex | number) :: complex
  def add(a, b) do
    case {a, b} do
      {{a1, a2}, {b1, b2}} -> {a1 + b1, a2 + b2}
      {a, {b1, b2}} -> {a + b1, a2 + b2}
      {{a1, a2}, b} -> {a1 + b, a2}
      {a, b} -> {a + b, 0}
    end
  end

  @doc """
  Subtract two complex numbers, or a real and a complex number
  """
  @spec sub(a :: complex | number, b :: complex | number) :: complex
  def sub(a, b) do
    case {a, b} do
      {{a1, a2}, {b1, b2}} -> {a1 - b1, a2 - b2}
      {a, {b1, b2}} -> {a - b1, a2 - b2}
      {{a1, a2}, b} -> {a1 - b, a2}
      {a, b} -> {a - b, 0}
    end
  end

  @doc """
  Divide two complex numbers, or a real and a complex number
  """
  @spec div(a :: complex | number, b :: complex | number) :: complex
  def div(a, b) do
    case {a, b} do
      {{a1, a2}, {b1, b2}} ->
        {
          (a1 * b1 + a2 * b2) / (b1 * b1 + b2 * b2),
          (a2 * b1 - a1 * b2) / (b1 * b1 + b2 * b2)
        }

      {a, {b1, b2}} ->
        {a / b1, a / b2}

      {{a1, a2}, b} ->
        {a1 / b, a2 / b}

      {a, b} ->
        {a / b, 0}
    end
  end

  @doc """
  Absolute value of a complex number
  """
  @spec abs(a :: complex) :: number
  def abs(a) do
    {a1, a2} = a
    :math.sqrt(a1 * a1 + a2 * a2)
  end

  @doc """
  Conjugate of a complex number
  """
  @spec conjugate(a :: complex) :: complex
  def conjugate(a) do
    {a1, a2} = a
    {a1, -a2}
  end

  @doc """
  Exponential of a complex number
  """
  @spec exp(a :: complex) :: complex
  def exp(a) do
    {a1, a2} = a
    {:math.exp(a1) * :math.cos(a2), :math.exp(a1) * :math.sin(a2)}
  end
end