
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180652d10(longlong param_1,undefined8 *param_2,uint *param_3)

{
  uint uVar1;
  char cVar2;
  undefined8 uVar3;
  undefined1 auStack_88 [32];
  undefined4 uStack_68;
  uint uStack_60;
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
  uStack_30 = 0xf;
  lStack_38 = 0;
  uStack_48 = 0;
  FUN_180577de0(&uStack_48,&UNK_1807c90ad,0);
  uVar1 = *param_3;
  if (uVar1 < 5) {
    param_2[3] = 0xf;
    param_2[2] = 0;
    *(undefined1 *)param_2 = 0;
    FUN_180577f30(param_2,param_1 + 0x58 + (longlong)(int)uVar1 * 0x20,0,0xffffffffffffffff);
    if (0xf < uStack_30) {
      __3_YAXPEAX_Z(CONCAT71(uStack_47,uStack_48));
    }
  }
  else {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar3 = FUN_18057a310();
      uStack_60 = *param_3;
      uStack_68 = 0x6d;
      FUN_18057a4b0(uVar3,4,&UNK_1807e58a8,&UNK_1807e5888);
    }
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

