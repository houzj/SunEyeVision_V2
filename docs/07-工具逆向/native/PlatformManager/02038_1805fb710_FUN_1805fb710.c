
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805fb710(undefined8 param_1,undefined8 param_2,ulonglong param_3)

{
  undefined1 auStack_48 [32];
  undefined8 uStack_28;
  ulonglong uStack_20;
  ulonglong uStack_18;
  ulonglong uStack_10;
  
  uStack_28 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_48;
  uStack_20 = 0xffffffffffffffff;
  do {
    uStack_20 = uStack_20 + 1;
  } while (*(char *)(param_3 + uStack_20) != '\0');
  uStack_18 = param_3 | 0x405000000000000;
  uStack_20 = uStack_20 & 0xffffffff;
  FUN_1805fba80(param_1,param_2,&uStack_20);
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_48);
  return;
}

