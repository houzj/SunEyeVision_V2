#include "iMVS-6000PlatformSDKC.h"
#include <cstdio>
int main()
{
    printf("IMVS_PF_MODULE_RESULT_INFO_LIST %zu\n", sizeof(IMVS_PF_MODULE_RESULT_INFO_LIST));
    printf("IMVS_PF_MODULE_RESULT_INFO %zu\n", sizeof(IMVS_PF_MODULE_RESULT_INFO));
    printf("IMVS_PF_OUTPUT_RESULT_INFO %zu\n", sizeof(IMVS_PF_OUTPUT_RESULT_INFO));
    printf("IMVS_PF_OUTPUT_PLATFORM_INFO %zu\n", sizeof(IMVS_PF_OUTPUT_PLATFORM_INFO));
    printf("IMVS_PF_MODULE_STRING_VALUE %zu\n", sizeof(IMVS_PF_MODULE_STRING_VALUE));
    printf("IMVS_PF_MODULE_PARAM %zu\n", sizeof(IMVS_PF_MODULE_PARAM));
    printf("IMVS_PF_MODULE_PARAM_LIST %zu\n", sizeof(IMVS_PF_MODULE_PARAM_LIST));
    return 0;
}
