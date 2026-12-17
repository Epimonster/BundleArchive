set(SDK upstream/C)

set(SOURCES
    ${SDK}/Alloc.c
    ${SDK}/CpuArch.c
    ${SDK}/LzFind.c
    ${SDK}/LzFindMt.c
    ${SDK}/LzmaEnc.c
    ${SDK}/LzmaDec.c
    ${SDK}/LzmaLib.c
    ${SDK}/Threads.c
    UnityLzma.c
)

add_library(lzma1900_static STATIC ${SOURCES})
add_library(lzma1900_shared SHARED ${SOURCES})

foreach(target lzma1900_static lzma1900_shared)
    target_include_directories(${target} PRIVATE ${SDK})

    set_target_properties(${target} PROPERTIES
        OUTPUT_NAME lzma1900
        POSITION_INDEPENDENT_CODE ON
    )
endforeach()

set_target_properties(lzma1900_shared PROPERTIES
    WINDOWS_EXPORT_ALL_SYMBOLS ON
    ARCHIVE_OUTPUT_NAME lzma1900_import
)

if(NOT WIN32)
    find_package(Threads REQUIRED)
    target_link_libraries(lzma1900_static PUBLIC Threads::Threads)
    target_link_libraries(lzma1900_shared PRIVATE Threads::Threads)
endif()