
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18058da20(undefined8 param_1)

{
  char cVar1;
  int iVar2;
  undefined4 uVar3;
  int *piVar4;
  undefined8 uVar5;
  undefined8 ***pppuVar6;
  undefined1 auStack_98 [32];
  undefined4 uStack_78;
  undefined8 *puStack_70;
  undefined4 uStack_68;
  undefined8 uStack_58;
  undefined8 **appuStack_50 [3];
  ulonglong uStack_38;
  undefined8 auStack_30 [3];
  ulonglong uStack_18;
  ulonglong uStack_10;
  
  uStack_58 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_98;
  FUN_18058d1f0(appuStack_50,param_1);
  pppuVar6 = appuStack_50;
  if (7 < uStack_38) {
    pppuVar6 = (undefined8 ***)appuStack_50[0];
  }
  iVar2 = _wremove(pppuVar6);
  if (iVar2 == -1) {
    piVar4 = (int *)_errno();
    if (*piVar4 != 0x11) {
      cVar1 = FUN_18057a5b0(3);
      if (cVar1 != '\0') {
        pppuVar6 = appuStack_50;
        if (7 < uStack_38) {
          pppuVar6 = (undefined8 ***)appuStack_50[0];
        }
        puStack_70 = (undefined8 *)FUN_1806ab720(auStack_30,pppuVar6);
        if (0xf < (ulonglong)puStack_70[3]) {
          puStack_70 = (undefined8 *)*puStack_70;
        }
        uVar3 = GetLastError();
        uVar5 = FUN_18057a310();
        uStack_78 = 0x232;
        uStack_68 = uVar3;
        FUN_18057a4b0(uVar5,3,&UNK_1807ca8e8,&UNK_1807ca8d8);
        if (0xf < uStack_18) {
          __3_YAXPEAX_Z(auStack_30[0]);
        }
      }
    }
  }
  if (7 < uStack_38) {
    __3_YAXPEAX_Z(appuStack_50[0]);
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_98);
  return;
}

