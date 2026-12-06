
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805910f0(undefined8 param_1,int param_2)

{
  longlong lVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  undefined1 *puVar5;
  longlong lVar6;
  undefined1 auStack_d8 [32];
  undefined4 uStack_b8;
  int iStack_b0;
  undefined *puStack_a8;
  undefined8 *puStack_a0;
  undefined8 uStack_98;
  undefined1 uStack_90;
  undefined7 uStack_8f;
  undefined8 uStack_80;
  ulonglong uStack_78;
  undefined1 uStack_70;
  undefined7 uStack_6f;
  undefined8 uStack_60;
  ulonglong uStack_58;
  undefined1 *puStack_50;
  undefined1 *puStack_48;
  undefined8 uStack_40;
  char acStack_38 [32];
  ulonglong uStack_18;
  longlong lVar7;
  
  uStack_40 = 0xfffffffffffffffe;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_d8;
  if (param_2 - 0x100U < 0x2229) {
    puStack_a8 = &UNK_1807ebe48;
    lVar6 = 0;
    puStack_a0 = (undefined8 *)0x0;
    uStack_98 = 0;
    puStack_a0 = (undefined8 *)FUN_1806a5a40();
    iVar3 = FUN_180590d00();
    if ((iVar3 != 0) && (cVar2 = FUN_18057a5b0(3), cVar2 != '\0')) {
      uVar4 = FUN_18057a310();
      uStack_b8 = 0x66;
      FUN_18057a4b0(uVar4,3,&UNK_1807cb558,&UNK_1807cb510);
    }
    acStack_38[0] = '\0';
    acStack_38[1] = '\0';
    acStack_38[2] = '\0';
    acStack_38[3] = '\0';
    acStack_38[4] = '\0';
    acStack_38[5] = '\0';
    acStack_38[6] = '\0';
    acStack_38[7] = '\0';
    acStack_38[8] = '\0';
    acStack_38[9] = '\0';
    acStack_38[10] = '\0';
    acStack_38[0xb] = '\0';
    acStack_38[0xc] = '\0';
    acStack_38[0xd] = '\0';
    acStack_38[0xe] = '\0';
    acStack_38[0xf] = '\0';
    acStack_38[0x10] = '\0';
    acStack_38[0x11] = '\0';
    acStack_38[0x12] = '\0';
    acStack_38[0x13] = '\0';
    acStack_38[0x14] = '\0';
    acStack_38[0x15] = '\0';
    acStack_38[0x16] = '\0';
    acStack_38[0x17] = '\0';
    acStack_38[0x18] = '\0';
    acStack_38[0x19] = '\0';
    acStack_38[0x1a] = '\0';
    acStack_38[0x1b] = '\0';
    acStack_38[0x1c] = '\0';
    acStack_38[0x1d] = '\0';
    acStack_38[0x1e] = '\0';
    acStack_38[0x1f] = 0;
    _snprintf(acStack_38,0x1f,&UNK_1807c90b0,param_2);
    puStack_48 = &uStack_70;
    uStack_58 = 0xf;
    uStack_60 = 0;
    uStack_70 = 0;
    if (acStack_38[0] != '\0') {
      lVar7 = -1;
      do {
        lVar6 = lVar7 + 1;
        lVar1 = lVar7 + 1;
        lVar7 = lVar6;
      } while (acStack_38[lVar1] != '\0');
    }
    FUN_180577de0(&uStack_70,acStack_38,lVar6);
    puStack_50 = &uStack_70;
    uStack_78 = 0xf;
    uStack_80 = 0;
    uStack_90 = 0;
    FUN_180577de0(&uStack_90,&UNK_1807cb5c8,0x14);
    puStack_48 = &uStack_90;
    puVar5 = (undefined1 *)FUN_1806a6ea0(&puStack_a0,&uStack_90);
    if (puVar5 != &uStack_70) {
      FUN_180577f30(puVar5,&uStack_70,0,0xffffffffffffffff);
    }
    if (0xf < uStack_78) {
      __3_YAXPEAX_Z(CONCAT71(uStack_8f,uStack_90));
    }
    uStack_78 = 0xf;
    uStack_80 = 0;
    uStack_90 = 0;
    if (0xf < uStack_58) {
      __3_YAXPEAX_Z(CONCAT71(uStack_6f,uStack_70));
    }
    iVar3 = FUN_180590e20();
    if ((iVar3 != 0) && (cVar2 = FUN_18057a5b0(4), cVar2 != '\0')) {
      uVar4 = FUN_18057a310();
      uStack_b8 = 0x70;
      FUN_18057a4b0(uVar4,4,&UNK_1807cb5a8,&UNK_1807cb510);
    }
    puStack_a8 = &UNK_1807ebe48;
    FUN_1806a52f0(&puStack_a0,&puStack_50,*puStack_a0,puStack_a0);
    __3_YAXPEAX_Z(puStack_a0);
  }
  else {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar4 = FUN_18057a310();
      uStack_b8 = 0x5e;
      iStack_b0 = param_2;
      FUN_18057a4b0(uVar4,4,&UNK_1807cb578,&UNK_1807cb510);
    }
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_d8);
  return;
}

