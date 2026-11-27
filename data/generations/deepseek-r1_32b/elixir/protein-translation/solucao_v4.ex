To solve this problem, we need to decode an RNA string into a list of proteins based on given codon mappings. The solution involves breaking down the RNA string into codons, translating each codon into its corresponding protein, and handling special cases such as stop codons and invalid inputs.

### Approach
1. **Input Validation**: Check if the length of the RNA string is a multiple of 3. If not, return an error since each codon must consist of exactly 3 nucleotides.
2. **Codon Splitting**: Split the RNA string into chunks of 3 nucleotides each, which are referred to as codons.
3. **Codon Translation**: Use a predefined mapping to translate each codon into its corresponding protein. If a codon is not found in the mapping, it is considered invalid.
4. **Stop Codon Handling**: If a stop codon is encountered, translation stops immediately, and the proteins translated so far are returned.
5. **Error Handling**: If an invalid codon is encountered, translation stops, and an error is returned.

### Solution Code
```elixir
defmodule ProteinTranslation do
  @doc """
  Given an RNA string, return a list of proteins specified by codons, in order.
  """
  @spec of_rna(String.t()) :: {:ok, list(String.t())} | {:error, String.t()}
  def of_rna(rna) do
    if String.length(rna) % 3 != 0 do
      {:error, "invalid RNA length"}
    else
      codons = String.graphemes(rna) |> Enum.chunk_every(3) |> Enum.map(&Enum.join/1)
      process_codons(codons, [])
    end
  end

  @doc """
  Given a codon, return the corresponding protein.

  UGU -> Cysteine
  UGC -> Cysteine