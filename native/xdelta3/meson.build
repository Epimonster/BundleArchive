project('xdelta3', 'c',
	default_options: [ 'c_std=gnu99', 'warning_level=3', 'default_library=shared' ],
	license: 'APL'
)

libxd3 = library('xd3'
	, 'xdelta3.c'
	, version: '3.1.0'
	, c_args: ['-DNOT_MAIN']
)

if get_option('build_cli')
	executable('xdelta3'
		, 'xdelta3.c'
		, c_args: ['-DXD3_MAIN']
	)
endif
