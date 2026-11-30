#include "query_word.h"

#include <algorithm>
#include <cctype>
#include <sstream>

static string word_key(string word)
{
    word.erase(std::remove_if(word.begin(), word.end(),
                              [](unsigned char ch) { return std::ispunct(ch); }), word.end());
    return word;
}

TextQuery::TextQuery(istream &input) : content(std::make_shared<vector<string>>())
{
    for (string line; std::getline(input, line);) {
        LineNumber line_number = content->size();
        content->push_back(line);
        std::istringstream line_stream(line);
        for (string token; line_stream >> token;) {
            string word = word_key(token);
            if (word.empty()) continue;
            auto &nos = wordInLineMap[word];
            if (!nos) nos = std::make_shared<set<LineNumber>>();
            nos->insert(line_number);
        }
    }
}

QueryResult TextQuery::query(const string& s) const
{
    static const auto no_lines = std::make_shared<const set<LineNumber>>();
    auto found = wordInLineMap.find(word_key(s));
    if (found == wordInLineMap.end()) return QueryResult(s, no_lines, content);
    return QueryResult(s, found->second, content);
}

ostream& print(ostream &out, const QueryResult &result)
{
    auto count = result.nos->size();
    out << result.word << ": " << count << (count == 1 ? " matching line\n" : " matching lines\n");
    for (LineNumber n : *result.nos)
        out << "\t(line " << n + 1 << ") " << (*result.input)[n] << '\n';
    return out;
}
