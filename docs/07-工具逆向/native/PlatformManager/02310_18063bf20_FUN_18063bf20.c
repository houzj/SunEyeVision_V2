
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18063bf20(longlong *param_1)

{
  char cVar1;
  int iVar2;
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
  param_1[1] = 0;
  if (*param_1 != 0) {
    iVar2 = FreeLibrary();
    if (iVar2 == 0) {
      iVar2 = GetLastError();
      if (iVar2 != 0) {
        cVar1 = FUN_18057a5b0(4);
        if (cVar1 != '\0') {
          puStack_40 = (undefined8 *)FUN_18063bb80(auStack_30);
          if (0xf < (ulonglong)puStack_40[3]) {
            puStack_40 = (undefined8 *)*puStack_40;
          }
          uVar3 = FUN_18057a310();
          uStack_48 = 0x36;
          FUN_18057a4b0(uVar3,4,&UNK_1807e3ad0,&UNK_1807e3ab0);
          if (0xf < uStack_18) {
            __3_YAXPEAX_Z(auStack_30[0]);
          }
        }
      }
    }
    *param_1 = 0;
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_68);
  return;
}

