
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18058ce70(longlong param_1,int param_2,longlong param_3,undefined8 param_4)

{
  char cVar1;
  undefined8 uVar2;
  undefined1 auStack_88 [32];
  undefined4 uStack_68;
  undefined8 uStack_58;
  undefined8 uStack_50;
  undefined1 uStack_48;
  undefined7 uStack_47;
  undefined8 uStack_38;
  ulonglong uStack_30;
  ulonglong uStack_28;
  
  uStack_50 = 0xfffffffffffffffe;
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_88;
  uStack_58 = param_4;
  if (((param_1 == 0) || (param_2 < 1)) || (param_3 == 0)) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar2 = FUN_18057a310();
      uStack_68 = 0x173;
      FUN_18057a4b0(uVar2,4,&UNK_1807ca810,&UNK_1807ca7f8);
    }
  }
  else {
    uStack_30 = 0xf;
    uStack_38 = 0;
    uStack_48 = 0;
    FUN_180577de0(&uStack_48,param_1,(longlong)param_2);
    FUN_18058cf50(&uStack_48,param_3,param_4);
    if (0xf < uStack_30) {
      __3_YAXPEAX_Z(CONCAT71(uStack_47,uStack_48));
    }
  }
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_88);
  return;
}

