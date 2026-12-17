#include "LzmaEnc.h"
#include "Alloc.h"

#ifdef _WIN32
#define EXPORT __declspec(dllexport)
#else
#define EXPORT
#endif

/* Verified recipe: -d19 -lc3 -lp0 -pb2 -eos -a1 -mfbt4 -fb64 -mt1 */
EXPORT int UnityLzmaCompress(
    const Byte* src,
    SizeT srcLen,
    Byte* dest,
    SizeT* destLen)
{
    CLzmaEncProps props;
    SizeT propsSize = 5;
    SizeT payloadSize;
    SRes result;

    if (*destLen < 5)
        return SZ_ERROR_OUTPUT_EOF;

    LzmaEncProps_Init(&props);
    props.level = 5;
    props.dictSize = 1 << 19;
    props.lc = 3;
    props.lp = 0;
    props.pb = 2;
    props.algo = 1;
    props.fb = 64;
    props.btMode = 1;
    props.numHashBytes = 4;
    props.numThreads = 1;
    props.writeEndMark = 1;

    payloadSize = *destLen - 5;

    result = LzmaEncode(
        dest + 5, &payloadSize,
        src, srcLen,
        &props,
        dest, &propsSize,
        1, NULL,
        &g_Alloc, &g_BigAlloc
    );

    *destLen = payloadSize + 5;
    return result;
}
