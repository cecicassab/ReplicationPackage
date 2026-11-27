defmodule ProteinTranslation do
  @doc """
  Given an RNA string, return a list of proteins specified by codons, in order.
  """
  @spec of_rna(String.t()) :: {:ok, list(String.t())} | {:error, String.t()}
  def of_rna(rna) do
    if rem(String.length(rna), 3) != 0 do
      {:error, "invalid RNA length"}
    else
      codons = String.graphemes(rna) |> Enum.chunk_every(3) |> Enum.map(&Enum.join/1)
      process_codons(codons, [])
    end
  end

  defp process_codons([], acc), do: {:ok, acc}
  defp process_codons([codon | rest], acc) do
    case of_codon(codon) do
      {:ok, "STOP"} ->
        {:ok, acc}
      {:ok, amino} ->
        process_codons(rest, acc ++ [amino])
      {:error, reason} ->
        {:error, reason}
    end
  end

  @doc """
  Given a codon, return the corresponding protein

  UGU -> Cysteine
  UGC -> Cysteine
  UUA -> Leucine
  UUG -> Leucine
  AUG -> Methionine
  UUU -> Phenylalanine
  UUC -> Phenylalanine
  UCU -> Serine
  UCC -> Serine
  UCA -> Serine
  UCG -> Serine
  UGG -> Tryptophan
  UAU -> Tyrosine
  UAC -> Tyrosine
  UAA -> STOP
  UAG -> STOP
  UGA -> STOP
  """
  @spec of_codon(String.t()) :: {:ok, String.t()} | {:error, String.t()}
  def of_codon(codon) do
    if String.length(codon) != 3 do
      {:error, "invalid codon"}
    else
      codon_map = %{
        "AUG" => "Methionine",
        "UUU" => "Phenylalanine",
        "UUC" => "Phenylalanine",
        "UUA" => "Leucine",
        "UUG" => "Leucine",
        "UCU" => "Serine",
        "UCC" => "Serine",
        "UCA" => "Serine",
        "UCG" => "Serine",
        "UGU" => "Cysteine",
        "UGC" => "Cysteine",
        "UGG" => "Tryptophan",
        "UAU" => "Tyrosine",
        "UAC" => "Tyrosine",
        "UAA" => "STOP",
        "UAG" => "STOP",
        "UGA" => "STOP"
      }
      case codon_map[codon] do
        nil -> {:error, "invalid codon"}
        amino -> {:ok, amino}
      end
    end
  end
end