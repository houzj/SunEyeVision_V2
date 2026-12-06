
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805955e0(undefined8 param_1,undefined8 *param_2,undefined8 param_3)

{
  longlong lVar1;
  undefined1 auStack_88 [32];
  undefined8 uStack_68;
  undefined4 uStack_58;
  undefined8 uStack_50;
  undefined1 uStack_48;
  undefined7 uStack_47;
  longlong lStack_38;
  ulonglong uStack_30;
  ulonglong uStack_28;
  
  uStack_50 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_88;
  uStack_58 = 0;
  lVar1 = FUN_1805820d0(param_3,&UNK_1807cc108,0);
  if (lVar1 == -1) {
    param_2[3] = 0xf;
    param_2[2] = 0;
    *(undefined1 *)param_2 = 0;
    FUN_180577f30(param_2,param_3,0);
  }
  else {
    uStack_30 = 0xf;
    lStack_38 = 0;
    uStack_48 = 0;
    FUN_180577f30(&uStack_48,param_3,0);
    uStack_68 = 0x16;
    FUN_180583b60(&uStack_48,lVar1,6,&UNK_1807cc0f0);
    param_2[3] = 0xf;
    param_2[2] = 0;
    *(undefined1 *)param_2 = 0;
    if (uStack_30 < 0x10) {
      if (lStack_38 != -1) {
        memmove(param_2,&uStack_48);
      }
    }
    else {
      *param_2 = CONCAT71(uStack_47,uStack_48);
    }
    param_2[2] = lStack_38;
    param_2[3] = uStack_30;
  }
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_88);
  return;
}

