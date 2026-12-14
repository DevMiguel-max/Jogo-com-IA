extends RefCounted

var base = "user://oficina"
var validate: Callable

func read_file(path):
	if not FileAccess.file_exists(path):
		return {}
	var file = FileAccess.open(path, FileAccess.READ)
	if not file or file.get_length() < 33 or file.get_length() > 16000000:
		return {}
	var digest = file.get_buffer(32)
	var data = file.get_buffer(file.get_length()-32)
	if digest != checksum(data):
		return {}
	var value = bytes_to_var(data)
	if value is Dictionary and validate.call(value):
		return value
	return {}

func checksum(data):
	var hash_ctx = HashingContext.new()
	hash_ctx.start(HashingContext.HASH_SHA256)
	hash_ctx.update(data)
	return hash_ctx.finish()

func load_game():
	for suffix in [".sav",".bak",".tmp"]:
		var data = read_file(base+suffix)
		if not data.is_empty():
			return data
	return {}

func write(data):
	if not validate.call(data):
		return false
	var bytes = var_to_bytes(data)
	var file = FileAccess.open(base+".tmp", FileAccess.WRITE)
	if not file:
		return false
	file.store_buffer(checksum(bytes))
	file.store_buffer(bytes)
	file.close()
	if read_file(base+".tmp").is_empty():
		return false
	var dir = DirAccess.open("user://")
	if not read_file(base+".sav").is_empty():
		if dir.rename(base+".sav",base+".bak") != OK:
			return false
	return dir.rename(base+".tmp",base+".sav") == OK

func encode(data):
	if not validate.call(data): return ""
	var payload=var_to_bytes(data).compress(FileAccess.COMPRESSION_DEFLATE)
	return Marshalls.raw_to_base64(checksum(payload)+payload)

func decode(text):
	if text.length()>5000000: return {}
	var raw=Marshalls.base64_to_raw(text.strip_edges())
	if raw.size()<=32: return {}
	var bytes=raw.slice(32)
	if checksum(bytes)!=raw.slice(0,32): return {}
	var data=bytes_to_var(bytes.decompress_dynamic(16000000,FileAccess.COMPRESSION_DEFLATE))
	if data is Dictionary and validate.call(data): return data
	return {}
