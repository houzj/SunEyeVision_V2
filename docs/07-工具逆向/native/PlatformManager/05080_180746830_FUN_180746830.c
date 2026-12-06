
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180746830(void)

{
  uint uVar1;
  ulonglong uStackX_8;
  ulonglong uStackX_10;
  uint uStackX_18;
  undefined4 uStackX_1c;
  
  uStackX_10 = 0;
  if (_DAT_1808559e0 == 0x2b992ddfa232) {
    GetSystemTimeAsFileTime(&uStackX_10);
    uStackX_8 = uStackX_10;
    uVar1 = GetCurrentThreadId();
    uStackX_8 = uStackX_8 ^ uVar1;
    uVar1 = GetCurrentProcessId();
    uStackX_8 = uStackX_8 ^ uVar1;
    QueryPerformanceCounter(&uStackX_18);
    _DAT_1808559e0 =
         ((ulonglong)uStackX_18 << 0x20 ^ CONCAT44(uStackX_1c,uStackX_18) ^ uStackX_8 ^
         (ulonglong)&uStackX_8) & 0xffffffffffff;
    if (_DAT_1808559e0 == 0x2b992ddfa232) {
      _DAT_1808559e0 = 0x2b992ddfa233;
    }
  }
  uRam00000001808559e8 = ~_DAT_1808559e0;
  return;
}

