public class EnemySpawnInfo
{
	private int _count;

	public EnemyType EType { get; set; }

	// BLOOD mod: halve zombie spawn counts (min 1) so waves don't pile up.
	public int Count
	{
		get { return _count; }
		set { _count = value / 2; if (_count < 1) _count = 1; }
	}

	public SpawnFromType From { get; set; }
}
