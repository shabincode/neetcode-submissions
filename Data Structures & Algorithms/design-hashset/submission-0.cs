public class MyHashSet {
    bool[] array;
    public MyHashSet() {
        array = new bool[1000001];
    }

    public void Add(int key) {
        array[key]=true;
        }

    public void Remove(int key) {array[key]=false;}

    public bool Contains(int key) {
        return array[key];
    }
}

/**
 * Your MyHashSet object will be instantiated and called as such:
 * MyHashSet obj = new MyHashSet();
 * obj.Add(key);
 * obj.Remove(key);
 * bool param_3 = obj.Contains(key);
 */