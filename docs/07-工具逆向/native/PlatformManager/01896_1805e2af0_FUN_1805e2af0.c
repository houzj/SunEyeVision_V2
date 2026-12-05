
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805e2af0(longlong param_1,undefined8 param_2,char *param_3)

{
  undefined4 uVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  char cVar4;
  int iVar5;
  undefined4 uVar6;
  uint uVar7;
  undefined8 uVar8;
  undefined1 *puVar9;
  undefined8 *puVar10;
  longlong lVar11;
  undefined4 uVar12;
  undefined1 auStack_f8 [32];
  undefined1 *puStack_d8;
  uint uStack_d0;
  undefined8 *puStack_b8;
  undefined8 *puStack_b0;
  undefined8 uStack_a8;
  undefined8 uStack_a0;
  undefined1 uStack_98;
  undefined7 uStack_97;
  undefined8 uStack_88;
  ulonglong uStack_80;
  undefined1 uStack_78;
  undefined7 uStack_77;
  undefined8 uStack_68;
  ulonglong uStack_60;
  undefined1 uStack_58;
  undefined7 uStack_57;
  undefined8 uStack_48;
  ulonglong uStack_40;
  ulonglong uStack_38;
  
  uStack_a0 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_f8;
  puStack_b8 = (undefined8 *)0x0;
  puStack_b0 = (undefined8 *)0x0;
  lVar11 = 0;
  uStack_a8 = 0;
  uStack_40 = 0xf;
  uStack_48 = 0;
  uStack_58 = 0;
  if (*param_3 != '\0') {
    lVar11 = -1;
    do {
      lVar11 = lVar11 + 1;
    } while (param_3[lVar11] != '\0');
  }
  FUN_180577de0(&uStack_58,param_3,lVar11);
  iVar5 = FUN_18058cf50(&uStack_58,&UNK_1807cd240,&puStack_b8);
  if (0xf < uStack_40) {
    __3_YAXPEAX_Z(CONCAT71(uStack_57,uStack_58));
  }
  puVar3 = puStack_b0;
  puVar10 = puStack_b8;
  if ((iVar5 == 0) && (7 < (ulonglong)((longlong)puStack_b0 - (longlong)puStack_b8 >> 5))) {
    if (0xf < (ulonglong)puStack_b8[3]) {
      puVar10 = (undefined8 *)*puStack_b8;
    }
    uVar6 = atoi(puVar10);
    LOCK();
    *(int *)(param_1 + 0x7d420) = *(int *)(param_1 + 0x7d420) + 1;
    UNLOCK();
    uVar1 = *(undefined4 *)(param_1 + 0x7d420);
    uStack_80 = 0xf;
    uStack_88 = 0;
    uStack_98 = 0;
    uVar12 = FUN_180577de0(&uStack_98,&UNK_1807c90ad,0);
    puVar3 = puStack_b8;
    puVar10 = puStack_b8 + 4;
    if (0xf < (ulonglong)puStack_b8[7]) {
      puVar10 = (undefined8 *)*puVar10;
    }
    puStack_d8 = &uStack_98;
    FUN_18066df90(uVar12,uVar6,puVar10,uVar1);
    uStack_60 = 0xf;
    uStack_68 = 0;
    uStack_78 = 0;
    FUN_180577de0(&uStack_78,&UNK_1807c90ad,0);
    puVar9 = &uStack_98;
    if (0xf < uStack_80) {
      puVar9 = (undefined1 *)CONCAT71(uStack_97,uStack_98);
    }
    uStack_d0 = uStack_d0 & 0xffffff00;
    puStack_d8 = &uStack_78;
    uVar7 = FUN_1805de710(param_1,puVar9,uStack_88,uVar1);
    if (0xf < uStack_60) {
      __3_YAXPEAX_Z(CONCAT71(uStack_77,uStack_78));
    }
    uStack_60 = 0xf;
    uStack_68 = 0;
    uStack_78 = 0;
    if (0xf < uStack_80) {
      __3_YAXPEAX_Z(CONCAT71(uStack_97,uStack_98));
    }
    puVar2 = puStack_b0;
    uStack_80 = 0xf;
    uStack_88 = 0;
    uStack_98 = 0;
    for (puVar10 = puVar3; puVar10 != puVar2; puVar10 = puVar10 + 4) {
      if (0xf < (ulonglong)puVar10[3]) {
        __3_YAXPEAX_Z(*puVar10);
      }
      puVar10[3] = 0xf;
      puVar10[2] = 0;
      *(undefined1 *)puVar10 = 0;
    }
    __3_YAXPEAX_Z(puVar3);
    cVar4 = FUN_18057a5b0(0);
    if (cVar4 != '\0') {
      uVar8 = FUN_18057a310();
      puStack_d8 = (undefined1 *)CONCAT44(puStack_d8._4_4_,0x136a);
      uStack_d0 = uVar7;
      FUN_18057a4b0(uVar8,0,&UNK_1807d8450,&UNK_1807d8348);
    }
  }
  else {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar8 = FUN_18057a310();
      puStack_d8 = (undefined1 *)CONCAT44(puStack_d8._4_4_,0x135e);
      FUN_18057a4b0(uVar8,4,&UNK_1807d8318,&UNK_1807d8348);
    }
    puVar2 = puVar10;
    if (puVar10 != (undefined8 *)0x0) {
      for (; puVar2 != puVar3; puVar2 = puVar2 + 4) {
        if (0xf < (ulonglong)puVar2[3]) {
          __3_YAXPEAX_Z(*puVar2);
        }
        puVar2[3] = 0xf;
        puVar2[2] = 0;
        *(undefined1 *)puVar2 = 0;
      }
      __3_YAXPEAX_Z(puVar10);
    }
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_f8);
  return;
}

