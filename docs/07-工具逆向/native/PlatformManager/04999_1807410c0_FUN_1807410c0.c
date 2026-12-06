
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1807410c0(undefined8 param_1,undefined4 *param_2)

{
  char cVar1;
  int iVar2;
  undefined *puVar3;
  uint uVar4;
  uint uVar5;
  uint uVar6;
  undefined4 uVar7;
  undefined4 uVar8;
  undefined4 uVar9;
  undefined4 uVar10;
  undefined1 auStack_98 [32];
  char acStack_78 [4];
  int iStack_74;
  undefined *puStack_70;
  undefined4 uStack_68;
  undefined4 uStack_64;
  undefined4 auStack_60 [2];
  undefined8 uStack_58;
  undefined4 uStack_48;
  undefined4 uStack_44;
  undefined4 uStack_40;
  undefined1 uStack_3c;
  undefined2 uStack_3b;
  undefined1 uStack_39;
  ulonglong uStack_38;
  
  uStack_58 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_98;
  if (param_2 != (undefined4 *)0x0) {
    uVar5 = 0;
    iStack_74 = 0;
    puStack_70 = (undefined *)0x0;
    iVar2 = FUN_180234070(200000000,3,&puStack_70);
    if (iVar2 != 0) {
      iStack_74 = FUN_180740a70(param_1,iVar2);
      uStack_64 = 0xffffffff;
      func_0x0001807464e2(&uStack_64,&UNK_18084e2c8);
    }
    uStack_48 = 0;
    uStack_44 = 0;
    uStack_40 = 0;
    uStack_3c = 0;
    uStack_3b = 0;
    uStack_39 = 0;
    uVar10 = 0;
    puVar3 = puStack_70;
    uVar7 = uStack_48;
    uVar8 = uStack_44;
    uVar9 = uStack_40;
    uVar4 = uVar5;
    uVar6 = uVar5;
    for (; uVar5 < *(uint *)(puVar3 + 4); uVar5 = uVar5 + 1) {
      if (*(ushort *)(puVar3 + (longlong)(int)uVar5 * 0x20e + 8) < 2) {
        uVar6 = uVar6 + 1;
        acStack_78[0] = '\x01';
        uStack_48 = 0;
        uStack_44 = 0;
        uStack_40 = 0;
        uStack_3c = 0;
        uStack_3b = 0;
        uStack_39 = 0;
        iStack_74 = FUN_180741380(param_1,puVar3 + (longlong)(int)uVar5 * 0x20e + 0x14,&uStack_48,
                                  acStack_78);
        puVar3 = puStack_70;
        if (iStack_74 == 0) {
          cVar1 = acStack_78[0];
          if ((acStack_78[0] == '\0') && (uVar4 = uVar4 + 1, 1 < (int)uVar4)) {
            iStack_74 = 0xe;
            uStack_68 = 0xffffffff;
            cVar1 = func_0x0001807464e2(&uStack_68,&UNK_18084e2c8);
          }
          puVar3 = puStack_70;
          if ((uVar5 == 0) || (cVar1 == '\0')) {
            uVar10 = CONCAT13(uStack_39,CONCAT21(uStack_3b,uStack_3c));
            uVar7 = uStack_48;
            uVar8 = uStack_44;
            uVar9 = uStack_40;
          }
        }
      }
    }
    if (uVar6 == 0) {
      iStack_74 = 2;
      auStack_60[0] = 0xffffffff;
      puVar3 = &UNK_18084e2c8;
      func_0x0001807464e2(auStack_60);
    }
    *param_2 = uVar7;
    param_2[1] = uVar8;
    param_2[2] = uVar9;
    param_2[3] = uVar10;
    if (puVar3 != (undefined *)0x0) {
      FUN_18008b3c0(puVar3);
    }
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_98);
  return;
}

