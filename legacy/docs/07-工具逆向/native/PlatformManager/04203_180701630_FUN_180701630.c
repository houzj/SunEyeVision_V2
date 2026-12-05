
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180701630(undefined1 *param_1,undefined4 param_2)

{
  char *pcVar1;
  longlong lVar2;
  undefined1 auStack_58 [32];
  undefined4 uStack_38;
  undefined1 auStack_30 [32];
  ulonglong uStack_10;
  
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_58;
  lVar2 = 0;
  uStack_38 = 0;
  pcVar1 = (char *)func_0x000180700ef0(param_2,auStack_30);
  *(undefined8 *)(param_1 + 0x18) = 0xf;
  *(undefined8 *)(param_1 + 0x10) = 0;
  *param_1 = 0;
  if (*pcVar1 != '\0') {
    lVar2 = -1;
    do {
      lVar2 = lVar2 + 1;
    } while (pcVar1[lVar2] != '\0');
  }
  FUN_180577de0(param_1,pcVar1,lVar2);
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_58);
  return;
}

