
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806e5e60(undefined1 *param_1,int param_2)

{
  longlong lVar1;
  longlong lVar2;
  undefined1 auStack_d8 [32];
  int iStack_b8;
  int iStack_b0;
  undefined4 uStack_a8;
  char acStack_98 [127];
  undefined1 uStack_19;
  ulonglong uStack_18;
  longlong lVar3;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_d8;
  lVar2 = 0;
  uStack_a8 = 0;
  iStack_b0 = param_2 % 1000;
  iStack_b8 = (param_2 / 1000) % 1000;
  _snprintf(acStack_98,0x80,&UNK_1807d9740,param_2 / 1000000);
  uStack_19 = 0;
  *(undefined8 *)(param_1 + 0x18) = 0xf;
  *(undefined8 *)(param_1 + 0x10) = 0;
  *param_1 = 0;
  if (acStack_98[0] != '\0') {
    lVar3 = -1;
    do {
      lVar2 = lVar3 + 1;
      lVar1 = lVar3 + 1;
      lVar3 = lVar2;
    } while (acStack_98[lVar1] != '\0');
  }
  FUN_180577de0(param_1,acStack_98,lVar2);
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_d8);
  return;
}

