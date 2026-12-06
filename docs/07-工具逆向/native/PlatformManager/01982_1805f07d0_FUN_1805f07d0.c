
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805f07d0(undefined8 param_1,int param_2,longlong param_3,longlong param_4)

{
  undefined8 *puVar1;
  char cVar2;
  int iVar3;
  undefined8 *puVar4;
  undefined8 uVar5;
  undefined *puVar6;
  longlong lVar7;
  undefined1 auStack_98 [32];
  undefined4 uStack_78;
  undefined *puStack_68;
  undefined8 uStack_60;
  undefined8 uStack_58;
  undefined8 auStack_50 [3];
  ulonglong uStack_38;
  ulonglong uStack_30;
  
  uStack_58 = 0xfffffffffffffffe;
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_98;
  FUN_1805c2570(param_4,param_3);
  if (param_2 != 1) {
    puStack_68 = &UNK_1807ea4f0;
    puVar4 = (undefined8 *)FUN_18069ea20(&puStack_68,auStack_50,param_3 + 0x18);
    puVar1 = (undefined8 *)(param_4 + 0x18);
    if (puVar1 != puVar4) {
      if (0xf < *(ulonglong *)(param_4 + 0x30)) {
        __3_YAXPEAX_Z(*puVar1);
      }
      *(undefined8 *)(param_4 + 0x30) = 0xf;
      *(undefined8 *)(param_4 + 0x28) = 0;
      *(undefined1 *)puVar1 = 0;
      FUN_180581c90(puVar1,puVar4);
    }
    if (0xf < uStack_38) {
      __3_YAXPEAX_Z(auStack_50[0]);
    }
    cVar2 = FUN_1805f0650(param_1,param_3 + 0x38);
    if (cVar2 != '\0') {
      puVar4 = (undefined8 *)FUN_18058c670(auStack_50);
      puVar1 = (undefined8 *)(param_4 + 0x38);
      if (puVar1 != puVar4) {
        if (0xf < *(ulonglong *)(param_4 + 0x50)) {
          __3_YAXPEAX_Z(*puVar1);
        }
        *(undefined8 *)(param_4 + 0x50) = 0xf;
        *(undefined8 *)(param_4 + 0x48) = 0;
        *(undefined1 *)puVar1 = 0;
        FUN_180581c90(puVar1,puVar4);
      }
      if (0xf < uStack_38) {
        __3_YAXPEAX_Z(auStack_50[0]);
      }
    }
    iVar3 = FUN_1805ee970(param_1,param_4);
    if (iVar3 != 0) {
      cVar2 = FUN_18057a5b0(4);
      if (cVar2 != '\0') {
        uVar5 = FUN_18057a310();
        uStack_78 = 0x2099;
        FUN_18057a4b0(uVar5,4,&UNK_1807d6d80,&UNK_1807db2e8);
      }
      goto code_r0x0001805f0a1d;
    }
  }
  uStack_60 = 0;
  puVar6 = (undefined *)FUN_1805befe0();
  puStack_68 = puVar6;
  lVar7 = FUN_1805d2890();
  uStack_60 = 1;
  *(longlong *)(puVar6 + 8) = lVar7;
  **(longlong **)(lVar7 + 8) = lVar7;
  iVar3 = FUN_1805dc480(param_1,&puStack_68);
  if (iVar3 == 0) {
    iVar3 = FUN_1805dbb10(param_1,&puStack_68);
    if ((iVar3 != 0) && (cVar2 = FUN_18057a5b0(4), cVar2 != '\0')) {
      uVar5 = FUN_18057a310();
      uStack_78 = 0x20ac;
      FUN_18057a4b0(uVar5,4,&UNK_1807db290,&UNK_1807db2e8);
    }
  }
  else {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar5 = FUN_18057a310();
      uStack_78 = 0x20a4;
      FUN_18057a4b0(uVar5,4,&UNK_1807db2b8,&UNK_1807db2e8);
    }
  }
  FUN_1805bef40(&puStack_68);
  __3_YAXPEAX_Z(puStack_68);
code_r0x0001805f0a1d:
  FUN_180745b60(uStack_30 ^ (ulonglong)auStack_98);
  return;
}

