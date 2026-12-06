
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180743890(undefined8 param_1,undefined8 param_2)

{
  undefined1 auStack_508 [32];
  undefined1 auStack_4e8 [48];
  undefined4 uStack_4b8;
  code *pcStack_3f0;
  ulonglong uStack_18;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_508;
  uStack_4b8 = 0x100001;
  GetThreadContext(param_2,auStack_4e8);
  pcStack_3f0 = FUN_180743f10;
  SetThreadContext(param_2,auStack_4e8);
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_508);
  return;
}

