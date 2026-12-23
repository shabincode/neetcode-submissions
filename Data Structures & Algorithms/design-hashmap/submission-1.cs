public class MyHashMap {
    private class Entry {
        public int Key;
        public int Value;
    }
    const int Size = 1000;
    List<List<Entry>> buckets = new List<List<Entry>>();
    public MyHashMap() {
        for (int i = 0; i < Size; i++) {
            buckets.Add(new List<Entry>());
        }
    }

    public void Put(int key, int value) {
        bool notExists = true;
        var bucketIndex = GetBucketIndex(key);
        foreach (Entry entry in buckets[bucketIndex]) {
            if (entry.Key == key) {
                entry.Value = value;
                notExists = false;
                break;
            }
        }
        if (notExists) {
            buckets[bucketIndex].Add(new Entry { Key = key, Value = value });
        }
    }

    public int Get(int key) {
        foreach (Entry entry in buckets[GetBucketIndex(key)]) {
            if (entry.Key == key) {
                return entry.Value;
            }
        }
        return -1;
    }

    public void Remove(int key) {
        var bucketIndex = GetBucketIndex(key);
        var list = buckets[bucketIndex];
        for (int i = 0; i < list.Count; i++) {
            if(key == list[i].Key){
                list.RemoveAt(i);
                break;
            }
        }
    }

    public int GetBucketIndex(int Key) {
        return Key % Size;
    }
}

/**
 * Your MyHashMap object will be instantiated and called as such:
 * MyHashMap obj = new MyHashMap();
 * obj.Put(key,value);
 * int param_2 = obj.Get(key);
 * obj.Remove(key);
 */