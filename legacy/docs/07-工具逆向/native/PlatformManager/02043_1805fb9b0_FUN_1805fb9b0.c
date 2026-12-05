
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805fb9b0(uint *param_1,ulonglong param_2)

{
  ulonglong uVar1;
  undefined1 auStack_58 [32];
  longlong alStack_38 [3];
  ulonglong uStack_20;
  ulonglong uStack_18;
  
  alStack_38[1] = 0xfffffffffffffffe;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_58;
  uVar1 = 0xffffffffffffffff;
  do {
    uVar1 = uVar1 + 1;
  } while (*(char *)(param_2 + uVar1) != '\0');
  uStack_20 = param_2 | 0x405000000000000;
  alStack_38[2] = uVar1 & 0xffffffff;
  FUN_1805fba80(param_1,alStack_38,alStack_38 + 2);
  if (alStack_38[0] == (*(ulonglong *)(param_1 + 2) & 0xffffffffffff) + (ulonglong)*param_1 * 0x20)
  {
    uRam00000001808793b8 = 0;
    uRam00000001808793c0 = 0;
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_58);
  return;
}

