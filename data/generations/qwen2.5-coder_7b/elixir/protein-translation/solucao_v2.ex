defmodule ProteinTranslation do
  @doc """
  Given an RNA string, return a list of proteins specified by codons, in order.
  """
  @spec of_rna(String.t()) :: {:ok, list(String.t())} | {:error, String.t()}
  def of_rna(rna) do
    rna
    |> String.graphemes()
    |> Enum.chunk_every(3)
    |> Enum.reduce_while([], fn codons, acc ->
      case Enum.join(codons) do
        "AUG" -> {:cont, ["Methionine" | acc]}
        "UUU" -> {:cont, ["Phenylalanine" | acc]}
        "UUC" -> {:cont, ["Phenylalanine" | acc]}
        "UUA" -> {:cont, ["Leucine" | acc]}
        "UUG" -> {:cont, ["Leucine" | acc]}
        "UCU" -> {:cont, ["Serine" | acc]}
        "UCC" -> {:cont, ["Serine" | acc]}
        "UCA" -> {:cont, ["Serine" | acc]}
        "UCG" -> {:cont, ["Serine" | acc]}
        "UAU" -> {:cont, ["Tyrosine" | acc]}
        "UAC" -> {:cont, ["Tyrosine" | acc]}
        "UGU" -> {:cont, ["Cysteine" | acc]}
        "UGC" -> {:cont, ["Cysteine" | acc]}
        "UGG" -> {:cont, ["Tryptophan" | acc]}
        "UAA" -> {:halt, Enum.reverse(acc)}
        "UAG" -> {:halt, Enum.reverse(acc)}
        "UGA" -> {:halt, Enum.reverse(acc)}
        _ -> {:halt, {:error, "Invalid codon"}}
      end
    end)
    |> case do
      {:halt, {:error, reason}} -> {:error, reason}
      {:halt, proteins} -> {:ok, Enum.reverse(proteins)}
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
    case codon do
      "AUG" -> {:ok, "Methionine"}
      "UUU" -> {:ok, "Phenylalanine"}
      "UUC" -> {:ok, "Phenylalanine"}
      "UUA" -> {:ok, "Leucine"}
      "UUG" -> {:ok, "Leucine"}
      "UCU" -> {:ok, "Serine"}
      "UCC" -> {:ok, "Serine"}
      "UCA" -> {:ok, "Serine"}
      "UCG" -> {:ok, "Serine"}
      "UAU" -> {:ok, "Tyrosine"}
      "UAC" -> {:ok, "Tyrosine"}
      "UGU" -> {:ok, "Cysteine"}
      "UGC" -> {:ok, "Cysteine"}
      "UGG" -> {:ok, "Tryptophan"}
      "UAA" -> {:ok, "STOP"}
      "UAG" -> {:ok, "STOP"}
      "UGA" -> {:ok, "STOP"}
      _ -> {:error, "Invalid codon"}
    end
  end
end