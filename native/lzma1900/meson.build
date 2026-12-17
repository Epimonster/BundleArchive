project('lzmasdk', 'c',
	default_options: [ 'c_std=gnu99', 'warning_level=3', 'default_library=shared' ]
)

lzmasdk_deps = []
lzmasdk_c_args = []
lzmasdk_srcs = [
	'upstream/Alloc.c',
	'upstream/CpuArch.c',
	'upstream/LzFind.c',
	'upstream/LzmaEnc.c',
	'upstream/LzmaDec.c',
	'upstream/LzmaLib.c',
	'UnityLzma.c',
]
if build_machine.system() == 'windows'
	thread_dep = dependency('threads')
	lzmasdk_deps += thread_dep
	lzmasdk_srcs += [ 'upstream/Threads.c', 'upstream/LzFindMt.c' ]
else
	lzmasdk_c_args += '-D_7ZIP_ST'
endif

library('lzmasdk'
	, sources: lzmasdk_srcs
	, version: '1.0'
	, dependencies: lzmasdk_deps
	, include_directories: 'upstream'
	, c_args: lzmasdk_c_args
)
