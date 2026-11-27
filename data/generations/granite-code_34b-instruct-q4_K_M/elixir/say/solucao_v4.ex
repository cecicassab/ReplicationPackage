defmodule Say do
  @doc """
  Translate a positive integer into English.
  """
  @spec in_english(integer) :: {atom, String.t()}
  def in_english(number) do
    number
    |> Integer.to_string()
    |> String.graphemes()
    |> Enum.reverse()
    |> Enum.with_index()
    |> Enum.reduce([], fn {c, i}, acc ->
      case i do
        0 ->
          case c do
            "0" -> acc ++ ["zero"]
            "1" -> acc ++ ["one"]
            "2" -> acc ++ ["two"]
            "3" -> acc ++ ["three"]
            "4" -> acc ++ ["four"]
            "5" -> acc ++ ["five"]
            "6" -> acc ++ ["six"]
            "7" -> acc ++ ["seven"]
            "8" -> acc ++ ["eight"]
            "9" -> acc ++ ["nine"]
          end

        1 ->
          case c do
            "0" -> acc
            "1" -> acc ++ ["ten"]
            "2" -> acc ++ ["twenty"]
            "3" -> acc ++ ["thirty"]
            "4" -> acc ++ ["forty"]
            "5" -> acc ++ ["fifty"]
            "6" -> acc ++ ["sixty"]
            "7" -> acc ++ ["seventy"]
            "8" -> acc ++ ["eighty"]
            "9" -> acc ++ ["ninety"]
          end

        2 ->
          case c do
            "0" -> acc
            "1" -> acc ++ ["eleven"]
            "2" -> acc ++ ["twelve"]
            "3" -> acc ++ ["thirteen"]
            "4" -> acc ++ ["fourteen"]
            "5" -> acc ++ ["fifteen"]
            "6" -> acc ++ ["sixteen"]
            "7" -> acc ++ ["seventeen"]
            "8" -> acc ++ ["eighteen"]
            "9" -> acc ++ ["nineteen"]
          end

        3 -> acc ++ ["hundred"]
        4 -> acc ++ ["thousand"]
        5 -> acc ++ ["million"]
        6 -> acc ++ ["billion"]
        _ -> acc
      end
    end)
    |> Enum.join(" ")
    |> String.capitalize()
    |> (&{:ok, &1}).()
  end
end