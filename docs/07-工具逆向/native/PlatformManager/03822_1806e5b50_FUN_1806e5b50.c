
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806e5b50(int param_1,int param_2,char *param_3)

{
  char cVar1;
  undefined8 uVar2;
  undefined8 uVar3;
  longlong lVar4;
  longlong lVar5;
  undefined1 auStack_e8 [32];
  undefined8 uStack_c8;
  undefined4 auStack_c0 [2];
  undefined *puStack_b8;
  undefined4 uStack_b0;
  undefined1 uStack_a8;
  undefined7 uStack_a7;
  undefined8 uStack_98;
  ulonglong uStack_90;
  undefined1 uStack_88;
  undefined7 uStack_87;
  undefined8 uStack_78;
  ulonglong uStack_70;
  undefined8 auStack_68 [3];
  ulonglong uStack_50;
  ulonglong uStack_48;
  
  uStack_c8 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_e8;
  lVar4 = -1;
  if (3000000 < param_2) {
    uVar2 = FUN_1806e5e60(auStack_68,3000000);
    uVar3 = FUN_1806e5e60(&uStack_88,param_2);
    auStack_c0[0] = 3;
    puStack_b8 = &UNK_180767b60;
    uStack_b0 = 0x43;
    uStack_90 = 0xf;
    uStack_98 = 0;
    uStack_a8 = 0;
    FUN_180581e20(&uStack_a8,&UNK_180767ba0,0x1e);
    FUN_180581d00(&uStack_a8,uVar3,0,0xffffffffffffffff);
    FUN_180581e20(&uStack_a8,&UNK_180767bc0,0x46);
    FUN_180581d00(&uStack_a8,uVar2,0,0xffffffffffffffff);
    FUN_180581e20(&uStack_a8,&UNK_180767c10,0xcd);
    lVar5 = 0;
    if (*param_3 != '\0') {
      lVar5 = -1;
      do {
        lVar5 = lVar5 + 1;
      } while (param_3[lVar5] != '\0');
    }
    FUN_180581e20(&uStack_a8,param_3,lVar5);
    FUN_180581e20(&uStack_a8,&UNK_180767ce0,3);
    FUN_1806e5800(auStack_c0);
    if (0xf < uStack_90) {
      func_0x000180745cac(CONCAT71(uStack_a7,uStack_a8));
    }
    uStack_90 = 0xf;
    uStack_98 = 0;
    uStack_a8 = 0;
    if (0xf < uStack_70) {
      func_0x000180745cac(CONCAT71(uStack_87,uStack_88));
    }
    uStack_70 = 0xf;
    uStack_78 = 0;
    uStack_88 = 0;
    if (0xf < uStack_50) {
      func_0x000180745cac(auStack_68[0]);
    }
  }
  if (param_1 < 3000000) {
    uVar2 = FUN_1806e5e60(auStack_68,3000000);
    uVar3 = FUN_1806e5e60(&uStack_88,param_1);
    auStack_c0[0] = 3;
    puStack_b8 = &UNK_180767b60;
    uStack_b0 = 0x4e;
    uStack_90 = 0xf;
    uStack_98 = 0;
    uStack_a8 = 0;
    FUN_180581e20(&uStack_a8,&UNK_180767ce8,0x2a);
    FUN_180581d00(&uStack_a8,uVar3,0,0xffffffffffffffff);
    FUN_180581e20(&uStack_a8,&UNK_180767d20,0x5d);
    FUN_180581d00(&uStack_a8,uVar2,0,0xffffffffffffffff);
    FUN_180581e20(&uStack_a8,&UNK_180767d80,0xdc);
    cVar1 = *param_3;
    lVar5 = 0;
    while (cVar1 != '\0') {
      lVar4 = lVar4 + 1;
      lVar5 = lVar4;
      cVar1 = param_3[lVar4];
    }
    FUN_180581e20(&uStack_a8,param_3,lVar5);
    FUN_180581e20(&uStack_a8,&UNK_180767ce0,3);
    FUN_1806e5800(auStack_c0);
    if (0xf < uStack_90) {
      func_0x000180745cac(CONCAT71(uStack_a7,uStack_a8));
    }
    uStack_90 = 0xf;
    uStack_98 = 0;
    uStack_a8 = 0;
    if (0xf < uStack_70) {
      func_0x000180745cac(CONCAT71(uStack_87,uStack_88));
    }
    uStack_70 = 0xf;
    uStack_78 = 0;
    uStack_88 = 0;
    if (0xf < uStack_50) {
      func_0x000180745cac(auStack_68[0]);
    }
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_e8);
  return;
}

