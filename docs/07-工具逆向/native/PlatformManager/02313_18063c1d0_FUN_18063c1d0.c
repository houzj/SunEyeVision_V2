
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18063c1d0(longlong *param_1,undefined8 param_2,undefined8 param_3)

{
  char cVar1;
  code *pcVar2;
  undefined8 uVar3;
  undefined1 auStack_68 [32];
  undefined4 uStack_48;
  undefined8 *puStack_40;
  undefined8 uStack_38;
  undefined8 auStack_30 [3];
  ulonglong uStack_18;
  ulonglong uStack_10;
  
  uStack_38 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_68;
  if ((*param_1 == 0) ||
     (pcVar2 = (code *)GetProcAddress(*param_1,&UNK_1807e3bf8), pcVar2 == (code *)0x0)) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      puStack_40 = (undefined8 *)FUN_18063bb80(auStack_30);
      if (0xf < (ulonglong)puStack_40[3]) {
        puStack_40 = (undefined8 *)*puStack_40;
      }
      uVar3 = FUN_18057a310();
      uStack_48 = 0x6f;
      FUN_18057a4b0(uVar3,4,&UNK_1807e3b88,&UNK_1807e3c88);
      if (0xf < uStack_18) {
        __3_YAXPEAX_Z(auStack_30[0]);
      }
    }
  }
  else {
    (*pcVar2)(FUN_1805d2de0,param_3);
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_68);
  return;
}

