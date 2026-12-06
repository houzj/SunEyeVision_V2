
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18058e730(longlong param_1,longlong param_2)

{
  char cVar1;
  int iVar2;
  undefined4 uVar3;
  undefined8 *puVar4;
  undefined8 uVar5;
  undefined1 auStack_98 [32];
  undefined4 uStack_78;
  undefined8 *puStack_70;
  undefined8 *puStack_68;
  undefined4 uStack_60;
  undefined8 uStack_58;
  undefined1 uStack_50;
  undefined7 uStack_4f;
  undefined8 uStack_40;
  ulonglong uStack_38;
  undefined8 auStack_30 [3];
  ulonglong uStack_18;
  ulonglong uStack_10;
  
  uStack_58 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_98;
  if ((param_1 == 0) || (param_2 == 0)) {
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar5 = FUN_18057a310();
      uStack_78 = 0x3bf;
      FUN_18057a4b0(uVar5,4,&UNK_1807caba0,&UNK_1807cab88);
    }
  }
  else {
    iVar2 = CopyFileW(param_1,param_2,0);
    if ((iVar2 == 0) && (cVar1 = FUN_18057a5b0(4), cVar1 != '\0')) {
      puVar4 = (undefined8 *)FUN_1806ab720(auStack_30,param_2);
      puStack_70 = (undefined8 *)FUN_1806ab720(&uStack_50,param_1);
      if (0xf < (ulonglong)puVar4[3]) {
        puVar4 = (undefined8 *)*puVar4;
      }
      if (0xf < (ulonglong)puStack_70[3]) {
        puStack_70 = (undefined8 *)*puStack_70;
      }
      uVar3 = GetLastError();
      uVar5 = FUN_18057a310();
      uStack_78 = 0x3cc;
      puStack_68 = puVar4;
      uStack_60 = uVar3;
      FUN_18057a4b0(uVar5,4,&UNK_1807cabd0,&UNK_1807cab88);
      if (0xf < uStack_38) {
        __3_YAXPEAX_Z(CONCAT71(uStack_4f,uStack_50));
      }
      uStack_38 = 0xf;
      uStack_40 = 0;
      uStack_50 = 0;
      if (0xf < uStack_18) {
        __3_YAXPEAX_Z(auStack_30[0]);
      }
    }
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_98);
  return;
}

