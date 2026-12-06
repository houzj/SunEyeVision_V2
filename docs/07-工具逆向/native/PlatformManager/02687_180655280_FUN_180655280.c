
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180655280(longlong *param_1,char *param_2,longlong param_3)

{
  char cVar1;
  undefined8 uVar2;
  longlong lVar3;
  undefined1 auStack_68 [32];
  undefined4 uStack_48;
  undefined8 uStack_38;
  undefined1 uStack_30;
  undefined7 uStack_2f;
  undefined8 uStack_20;
  ulonglong uStack_18;
  ulonglong uStack_10;
  
  uStack_38 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_68;
  if ((param_2 == (char *)0x0) || (param_3 == 0)) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar2 = FUN_18057a310();
      uStack_48 = 0x1d7;
      FUN_18057a4b0(uVar2,4,&UNK_1807e5f78,&UNK_1807e5f48);
    }
  }
  else {
    uStack_18 = 0xf;
    uStack_20 = 0;
    uStack_30 = 0;
    if (*param_2 != '\0') {
      lVar3 = -1;
      do {
        lVar3 = lVar3 + 1;
      } while (param_2[lVar3] != '\0');
    }
    FUN_180577de0(&uStack_30);
    (**(code **)(*param_1 + 0x160))(param_1,&uStack_30);
    if (0xf < uStack_18) {
      __3_YAXPEAX_Z(CONCAT71(uStack_2f,uStack_30));
    }
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_68);
  return;
}

