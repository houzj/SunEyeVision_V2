
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806a14b0(undefined8 param_1,longlong *param_2,undefined8 param_3,undefined8 param_4)

{
  char cVar1;
  undefined8 uVar2;
  code *pcVar3;
  undefined1 auStack_68 [32];
  undefined4 uStack_48;
  undefined8 *puStack_40;
  undefined8 uStack_38;
  undefined8 auStack_30 [3];
  ulonglong uStack_18;
  ulonglong uStack_10;
  
  uStack_38 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_68;
  if (*param_2 == 0) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar2 = FUN_18057a310();
      uStack_48 = 0x11b;
      FUN_18057a4b0(uVar2,4,&UNK_1807eafa0,&UNK_1807eafd0);
    }
  }
  else {
    pcVar3 = (code *)GetProcAddress(*param_2,&UNK_1807eb030);
    if (pcVar3 == (code *)0x0) {
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 != '\0') {
        puStack_40 = (undefined8 *)FUN_18063bb80(auStack_30);
        if (0xf < (ulonglong)puStack_40[3]) {
          puStack_40 = (undefined8 *)*puStack_40;
        }
        uVar2 = FUN_18057a310();
        uStack_48 = 0x122;
        FUN_18057a4b0(uVar2,4,&UNK_1807eaff0,&UNK_1807eafd0);
        if (0xf < uStack_18) {
          __3_YAXPEAX_Z(auStack_30[0]);
        }
      }
    }
    else {
      (*pcVar3)(param_3,param_4);
    }
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_68);
  return;
}

