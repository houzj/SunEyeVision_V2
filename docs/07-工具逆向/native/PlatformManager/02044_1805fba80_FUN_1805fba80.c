
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805fba80(uint *param_1,ulonglong *param_2,undefined8 param_3)

{
  char cVar1;
  undefined1 auStack_58 [32];
  undefined8 uStack_38;
  undefined8 uStack_30;
  undefined8 uStack_28;
  ulonglong uStack_20;
  
  uStack_38 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_58;
  *param_2 = *(ulonglong *)(param_1 + 2) & 0xffffffffffff;
  if (*param_2 != (ulonglong)*param_1 * 0x20 + (*(ulonglong *)(param_1 + 2) & 0xffffffffffff)) {
    do {
      uStack_30 = 0;
      uStack_28 = 0x1f6000000000000;
      cVar1 = FUN_1805fc0f0(*param_2,&uStack_30);
      if ((cVar1 == '\0') && (cVar1 = FUN_1805fbd10(param_3,*param_2), cVar1 != '\0')) break;
      *param_2 = *param_2 + 0x20;
    } while (*param_2 != (ulonglong)*param_1 * 0x20 + (*(ulonglong *)(param_1 + 2) & 0xffffffffffff)
            );
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_58);
  return;
}

