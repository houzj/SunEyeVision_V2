
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806a1330(undefined8 param_1,longlong *param_2,longlong param_3,longlong param_4)

{
  char cVar1;
  int iVar2;
  code *pcVar3;
  undefined8 uVar4;
  undefined1 auStack_78 [32];
  undefined4 uStack_58;
  undefined8 *puStack_50;
  int iStack_48;
  undefined8 uStack_38;
  undefined8 auStack_30 [3];
  ulonglong uStack_18;
  ulonglong uStack_10;
  
  uStack_38 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  if (((*param_2 == 0) || (param_3 == 0)) || (param_4 == 0)) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar4 = FUN_18057a310();
      uStack_58 = 0xfc;
      FUN_18057a4b0(uVar4,4,&UNK_1807eadb0,&UNK_1807eaea0);
    }
  }
  else {
    pcVar3 = (code *)GetProcAddress(*param_2,&UNK_1807ead98);
    if (pcVar3 == (code *)0x0) {
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 != '\0') {
        puStack_50 = (undefined8 *)FUN_18063bb80(auStack_30);
        if (0xf < (ulonglong)puStack_50[3]) {
          puStack_50 = (undefined8 *)*puStack_50;
        }
        uVar4 = FUN_18057a310();
        uStack_58 = 0x105;
        FUN_18057a4b0(uVar4,4,&UNK_1807eae20,&UNK_1807eaea0);
        if (0xf < uStack_18) {
          __3_YAXPEAX_Z(auStack_30[0]);
        }
      }
    }
    else {
      iVar2 = (*pcVar3)(param_3,param_4);
      if ((iVar2 != 0) && (cVar1 = FUN_18057a5b0(4), cVar1 != '\0')) {
        uVar4 = FUN_18057a310();
        uStack_58 = 0x10c;
        puStack_50 = (undefined8 *)(param_4 + 8);
        iStack_48 = iVar2;
        FUN_18057a4b0(uVar4,4,&UNK_1807eade0,&UNK_1807eaea0);
      }
    }
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_78);
  return;
}

