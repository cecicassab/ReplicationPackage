(ns food-chain)

(defn recite
  "Returns the lyrics of the song: 'I Know an Old Lady Who Swallowed a Fly.'"
  [start-verse end-verse]
  (let [animals ["fly" "spider" "bird" "cat" "dog" "goat" "cow" "horse"]
        lines [["I know an old lady who swallowed a fly."
                "I don't know why she swallowed the fly. Perhaps she'll die."]
               ["I know an old lady who swallowed a spider."
                "It wriggled and jiggled and tickled inside her."
                "She swallowed the spider to catch the fly."]
               ["I know an old lady who swallowed a bird."
                "How absurd to swallow a bird!"
                "She swallowed the bird to catch the spider that wriggled and jiggled and tickled inside her."]
               ["I know an old lady who swallowed a cat."
                "Imagine that, to swallow a cat!"
                "She swallowed the cat to catch the bird."]
               ["I know an old lady who swallowed a dog."
                "What a hog, to swallow a dog!"
                "She swallowed the dog to catch the cat."]
               ["I know an old lady who swallowed a goat."
                "Just opened her throat and swallowed a goat!"
                "She swallowed the goat to catch the dog."]
               ["I know an old lady who swallowed a cow."
                "I don't know how she swallowed a cow!"
                "She swallowed the cow to catch the goat."]
               ["I know an old lady who swallowed a horse."
                "She's dead, of course!"]]]
    (flatten (map #(take % lines) (range (- start-verse 1) end-verse)))))