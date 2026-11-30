#include "../src/12-dynamic-allocate-momery/query_word.h"

#include <cstdlib>
#include <fstream>
#include <iostream>
#include <sstream>
#include <type_traits>

void expect_output(const QueryResult &result, const std::string &expected)
{
    std::ostringstream output;
    if (&print(output, result) != &output || output.str() != expected) {
        std::cerr << "Expected:\n" << expected << "Got:\n" << output.str();
        std::exit(1);
    }
}

QueryResult query_after_index_destruction()
{
    std::istringstream input("First line.\n\nbook, book! co-op.\nBook book.\n");
    TextQuery index(input);
    expect_output(index.query("missing"), "missing: 0 matching lines\n");
    expect_output(index.query("Book"), "Book: 1 matching line\n\t(line 4) Book book.\n");
    expect_output(index.query("co-op"), "co-op: 1 matching line\n\t(line 3) book, book! co-op.\n");
    return index.query("book");
}

int main()
{
    static_assert(std::is_constructible<TextQuery, std::ifstream &>::value, "File streams are supported");
    expect_output(query_after_index_destruction(),
                  "book: 2 matching lines\n\t(line 3) book, book! co-op.\n\t(line 4) Book book.\n");

    std::istringstream punctuation("... !?");
    TextQuery no_words(punctuation);
    expect_output(no_words.query("!?"), "!?: 0 matching lines\n");
    expect_output(no_words.query(""), ": 0 matching lines\n");

    std::istringstream empty;
    expect_output(TextQuery(empty).query("book"), "book: 0 matching lines\n");
    std::cout << "Text query checks passed.\n";
}
