def encode(str) do
  normalized = String.downcase(str) |> String.replace(~r/[^a-z]/, "")
  len = String.length(normalized)

  if len == 0 do
    return ""
  end

  r = floor(:math.sqrt(len))
  c = ceil(:math.sqrt(len))

  if r * c < len do
    r = c
    c = r
  end

  pad_length = r * c - len
  padded = normalized <> String.duplicate(" ", pad_length)

  rows = for i <- 0..r-1 do
    String.slice(padded, i * c, c)
  end

  encoded = Enum.reduce(0..c-1, "", fn j, acc ->
    Enum.reduce(0..r-1, acc, fn i, acc2 ->
      row = Enum.at(rows, i)
      char = String.slice(row, j, 1)
      acc2 <> char
    end)
  end)

  chunks = for i <- 0..c-1 do
    String.slice(encoded, i * r, r)
  end

  Enum.join(chunks, " ")
end