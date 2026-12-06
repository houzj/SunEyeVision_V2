
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18058e8b0(undefined8 *param_1)

{
  char cVar1;
  int iVar2;
  undefined8 *puVar3;
  undefined8 uVar4;
  undefined1 auStack_78 [32];
  undefined8 uStack_58;
  undefined2 uStack_50;
  undefined6 uStack_4e;
  undefined8 uStack_40;
  ulonglong uStack_38;
  undefined8 auStack_30 [3];
  ulonglong uStack_18;
  ulonglong uStack_10;
  
  uStack_58 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  FUN_180582c10(param_1,&UNK_1807c92c0,0);
  iVar2 = FUN_18058ca30(param_1);
  if (iVar2 == 0) {
    cVar1 = FUN_18058cda0(param_1);
    if (cVar1 == '\0') {
      puVar3 = (undefined8 *)FUN_18058cb30(&uStack_50);
      if (param_1 != puVar3) {
        if (7 < (ulonglong)param_1[3]) {
          __3_YAXPEAX_Z(*param_1);
        }
        param_1[3] = 7;
        param_1[2] = 0;
        *(undefined2 *)param_1 = 0;
        FUN_180582320(param_1,puVar3);
      }
      if (7 < uStack_38) {
        __3_YAXPEAX_Z(CONCAT62(uStack_4e,uStack_50));
      }
    }
    uVar4 = FUN_180583420(auStack_30,param_1,&UNK_1807c92bc);
    puVar3 = (undefined8 *)FUN_180583510(&uStack_50,uVar4,&UNK_1807cac08);
    if (param_1 != puVar3) {
      if (7 < (ulonglong)param_1[3]) {
        __3_YAXPEAX_Z(*param_1);
      }
      param_1[3] = 7;
      param_1[2] = 0;
      *(undefined2 *)param_1 = 0;
      FUN_180582320(param_1,puVar3);
    }
    if (7 < uStack_38) {
      __3_YAXPEAX_Z(CONCAT62(uStack_4e,uStack_50));
    }
    uStack_38 = 7;
    uStack_40 = 0;
    uStack_50 = 0;
    if (7 < uStack_18) {
      __3_YAXPEAX_Z(auStack_30[0]);
    }
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_78);
  return;
}

