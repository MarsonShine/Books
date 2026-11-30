#ifndef CPPPRIMER_QUERY_WORD_H
#define CPPPRIMER_QUERY_WORD_H

#include <vector>
#include <string>
#include <iostream>
#include <fstream>
#include <memory>
#include <map>
#include <set>

using std::string; using std::vector; 
using std::cout; using std::ifstream; using std::ostream; using std::istream;
using std::map; using std::set;
using std::shared_ptr;

typedef string::size_type LineNumber;

class QueryResult;
class TextQuery {
public:
    TextQuery(istream& input);
    QueryResult query(const string&) const;
private:
    shared_ptr<vector<string>> content;
    map<string, shared_ptr<set<LineNumber>>> wordInLineMap;
};

class QueryResult {
    friend ostream& print(ostream&, const QueryResult&);
public:
    QueryResult(const string &s, shared_ptr<const set<LineNumber>> lines, shared_ptr<const vector<string>> text)
        : word(s), nos(lines), input(text) { }
private:
    string word;
    shared_ptr<const set<LineNumber>> nos;
    shared_ptr<const vector<string>> input;
};

std::ostream& print(std::ostream &, const QueryResult&);
#endif
