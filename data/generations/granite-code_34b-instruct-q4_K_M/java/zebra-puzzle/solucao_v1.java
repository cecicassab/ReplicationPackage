class ZebraPuzzle {
    String getWaterDrinker() {
        String[] nationality = {"Englishman", "Spaniard", "Ukrainian", "Norwegian", "Japanese"};
        String[] pet = {"dog", "horse", "snail", "fox", "zebra"};
        String[] beverage = {"tea", "coffee", "milk", "water", "orange juice"};
        String[] hobby = {"chess", "dancing", "football", "reading", "painting"};
        String[] color = {"red", "blue", "green", "yellow", "ivory"};

        for (int i = 0; i < 5; i++) {
            if (color[i].equals("green")) {
                if (beverage[i].equals("coffee")) {
                    if (nationality[i].equals("Englishman")) {
                        if (pet[i].equals("dog")) {
                            if (hobby[i].equals("dancing")) {
                                if (beverage[i + 1].equals("tea")) {
                                    if (nationality[i + 1].equals("Ukrainian")) {
                                        if (pet[i + 1].equals("snail")) {
                                            if (hobby[i + 1].equals("football")) {
                                                if (beverage[i + 2].equals("milk")) {
                                                    if (nationality[i + 2].equals("Norwegian")) {
                                                        if (pet[i + 2].equals("fox")) {
                                                            if (hobby[i + 2].equals("reading")) {
                                                                if (beverage[i + 3].equals("water")) {
                                                                    if (nationality[i + 3].equals("Japanese")) {
                                                                        if (pet[i + 3].equals("zebra")) {
                                                                            if (hobby[i + 3].equals("painting")) {
                                                                                return nationality[i] + " drinks water";
                                                                            }
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        return "Error";
    }

    String getZebraOwner() {
        String[] nationality = {"Englishman", "Spaniard", "Ukrainian", "Norwegian", "Japanese"};
        String[] pet = {"dog", "horse", "snail", "fox", "zebra"};
        String[] beverage = {"tea", "coffee", "milk", "water", "orange juice"};
        String[] hobby = {"chess", "dancing", "football", "reading", "painting"};
        String[] color = {"red", "blue", "green", "yellow", "ivory"};

        for (int i = 0; i < 5; i++) {
            if (color[i].equals("green")) {
                if (beverage[i].equals("coffee")) {
                    if (nationality[i].equals("Englishman")) {
                        if (pet[i].equals("dog")) {
                            if (hobby[i].equals("dancing")) {
                                if (beverage[i + 1].equals("tea")) {
                                    if (nationality[i + 1].equals("Ukrainian")) {
                                        if (pet[i + 1].equals("snail")) {
                                            if (hobby[i + 1].equals("football")) {
                                                if (beverage[i + 2].equals("milk")) {
                                                    if (nationality[i + 2].equals("Norwegian")) {
                                                        if (pet[i + 2].equals("fox")) {
                                                            if (hobby[i + 2].equals("reading")) {
                                                                if (beverage[i + 3].equals("water")) {
                                                                    if (nationality[i + 3].equals("Japanese")) {
                                                                        if (pet[i + 3].equals("zebra")) {
                                                                            if (hobby[i + 3].equals("painting")) {
                                                                                return nationality[i + 3] + " owns the zebra";
                                                                            }
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }
        return "Error";
    }
}