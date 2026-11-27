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
    real =
      case {a, b} do
        {{ar, ai}, {br, bi}} -> ar * br - ai * bi
        {ar, {br, bi}} -> ar * br
        {{ar, ai}, br} -> ar * br
        {ar, br} -> ar * br
      end

    imaginary =
      case {a, b} do
        {{ar, ai}, {br, bi}} -> ar * bi + ai * br
        {ar, {br, bi}} -> ar * bi
        {{ar, ai}, br} -> ai * br
        {ar, br} -> 0
      end

    {real, imaginary}
  end

  @doc """
  Add two complex numbers, or a real and a complex number
  """
  @spec add(a :: complex | number, b :: complex | number) :: complex
  def add(a, b) do
    real =
      case {a, b} do
        {{ar, ai}, {br, bi}} -> ar + br
        {ar, {br, bi}} -> ar + br
        {{ar, ai}, br} -> ar + br
        {ar, br} -> ar + br
      end

    imaginary =
      case {a, b} do
        {{ar, ai}, {br, bi}} -> ai + bi
        {ar, {br, bi}} -> bi
        {{ar, ai}, br} -> ai
        {ar, br} -> 0
      end

    {real, imaginary}
  end

  @doc """
  Subtract two complex numbers, or a real and a complex number
  """
  @spec sub(a :: complex | number, b :: complex | number) :: complex
  def sub(a, b) do
    real =
      case {a, b} do
        {{ar, ai}, {br, bi}} -> ar - br
        {ar, {br, bi}} -> ar - br
        {{ar, ai}, br} -> ar - br
        {ar, br} -> ar - br
      end

    imaginary =
      case {a, b} do
        {{ar, ai}, {br, bi}} -> ai - bi
        {ar, {br, bi}} -> -bi
        {{ar, ai}, br} -> ai
        {ar, br} -> 0
      end

    {real, imaginary}
  end

  @doc """
  Divide two complex numbers, or a real and a complex number
  """
  @spec div(a :: complex | number, b :: complex | number) :: complex
  def div(a, b) do
    real =
      case {a, b} do
        {{ar, ai}, {br, bi}} -> (ar * br + ai * bi) / (br * br + bi * bi)
        {ar, {br, bi}} -> ar / (br * br + bi * bi)
        {{ar, ai}, br} -> ar / br
        {ar, br} -> ar / br
      end

    imaginary =
      case {a, b} do
        {{ar, ai}, {br, bi}} -> (ai * br - ar * bi) / (br * br + bi * bi)
        {ar, {br, bi}} -> -ar * bi / (br * br + bi * bi)
        {{ar, ai}, br} -> ai / br
        {ar, br} -> 0
      end

    {real, imaginary}
  end

  @doc """
  Absolute value of a complex number
  """
  @spec abs(a :: complex) :: number
  def abs(a) do
    real = a |> real()
    imaginary = a |> imaginary()
    :math.sqrt(real * real + imaginary * imaginary)
  end

  @doc """
  Conjugate of a complex number
  """
  @spec conjugate(a :: complex) :: complex
  def conjugate(a) do
    real = a |> real()
    imaginary = a |> imaginary()
    {real, -imaginary}
  end

  @doc """
  Exponential of a complex number
  """
  @spec exp(a :: complex) :: complex
  def exp(a) do
    real = a |> real()
    imaginary = a |> imaginary()
    exp_real = :math.exp(real)
    {exp_real * :math.cos(imaginary), exp_real * :math.sin(imaginary)}
  end
end