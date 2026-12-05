
ulonglong FUN_1806a3a60(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  longlong lVar1;
  ulonglong uVar2;
  undefined8 uVar3;
  
  uVar3 = 0xfffffffffffffffe;
  lVar1 = param_1 + 0x238;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  uVar2 = FUN_18069a5e0(0x1808f6a10,param_1 + 0x228,param_2,param_4,uVar3);
  if (lVar1 != 0) {
    LeaveCriticalSection(lVar1);
    uVar2 = uVar2 & 0xffffffff;
  }
  return uVar2;
}

