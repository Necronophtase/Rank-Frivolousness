from collections.abc import Callable
from collections import defaultdict 
import random

class TurnHaver:
    def __init__(self, name:str, turns:int, initiative : Callable[[], int], priority:int=0):
        self.initiative = initiative
        self.turns = turns
        self.name = name
        # priority 0 for players, priority 1 for monsters, priority 2 for players that win ties i.e. with Pilgrim's Token
        self.priority = priority

def d(n:int):
    return random.randint(1, n)

turn_havers = [
    TurnHaver("Alice", 2, lambda:d(20)+5),
    TurnHaver("Bob", 3, lambda:d(10)),
    TurnHaver("Eve", 4, lambda: d(20)-d(20))
]
def round():
    init_dict = defaultdict(list)
    for haver in turn_havers:
        for turn in range(haver.turns):
            turn_init = haver.initiative()
            init_dict[turn_init].append(haver)
    turns = []
    for k,v in sorted(init_dict.items(), key=lambda kv:kv[0], reverse=True):
        random.shuffle(v)
        v.sort(key=lambda h:h.priority)
        turns+=[h.name[0]+" "+str(k) for h in v]
    print(turns)
for i in range(5):
    round()