
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18059eb60(undefined8 param_1,char *param_2,longlong param_3,undefined8 param_4,
                  longlong *param_5)

{
  undefined8 *puVar1;
  char cVar2;
  int iVar3;
  longlong lVar4;
  longlong lVar5;
  undefined8 uVar6;
  undefined8 *puVar7;
  undefined1 *puVar8;
  undefined8 *puVar9;
  undefined1 auStack_e8 [32];
  undefined4 uStack_c8;
  char *pcStack_c0;
  undefined8 *puStack_b8;
  undefined8 uStack_b0;
  undefined1 uStack_a8;
  undefined7 uStack_a7;
  undefined8 uStack_98;
  ulonglong uStack_90;
  undefined1 uStack_88;
  undefined7 uStack_87;
  undefined8 uStack_78;
  ulonglong uStack_70;
  undefined1 uStack_68;
  undefined7 uStack_67;
  undefined8 uStack_58;
  ulonglong uStack_50;
  ulonglong uStack_48;
  
  uStack_b0 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_e8;
  if ((param_2 == (char *)0x0) || (param_3 == 0)) goto code_r0x00018059ee41;
  uStack_90 = 0xf;
  uStack_98 = 0;
  uStack_a8 = 0;
  if (*param_2 == '\0') {
    lVar4 = 0;
  }
  else {
    lVar4 = -1;
    do {
      lVar4 = lVar4 + 1;
    } while (param_2[lVar4] != '\0');
  }
  FUN_180577de0(&uStack_a8,param_2,lVar4);
  lVar4 = FUN_1805820d0(&uStack_a8,&UNK_1807cd47c,0,1);
  if (lVar4 - 2U < 0xfffffffffffffffd) {
    lVar5 = FUN_1805820d0(&uStack_a8,&UNK_1807cd47c,lVar4 + 1,1);
    if (lVar5 == -1) {
      cVar2 = FUN_18057a5b0(4);
      if (cVar2 != '\0') {
        uVar6 = FUN_18057a310();
        uStack_c8 = 0x4c5;
        goto code_r0x00018059ee07;
      }
    }
    else {
      FUN_1805815f0(&uStack_a8,&uStack_68,1,lVar4 + -1);
      puVar8 = &uStack_68;
      if (0xf < uStack_50) {
        puVar8 = (undefined1 *)CONCAT71(uStack_67,uStack_68);
      }
      iVar3 = atoi(puVar8);
      FUN_1805815f0(&uStack_a8,&uStack_88,lVar4 + 1,(lVar5 - lVar4) + -1);
      puVar8 = &uStack_88;
      if (0xf < uStack_70) {
        puVar8 = (undefined1 *)CONCAT71(uStack_87,uStack_88);
      }
      atoi(puVar8);
      puVar1 = (undefined8 *)*param_5;
      cVar2 = *(char *)((longlong)puVar1[1] + 0x19);
      puStack_b8 = puVar1;
      puVar9 = (undefined8 *)puVar1[1];
      while (cVar2 == '\0') {
        if (*(int *)(puVar9 + 4) < iVar3) {
          puVar7 = (undefined8 *)puVar9[2];
          puVar9 = puStack_b8;
        }
        else {
          puVar7 = (undefined8 *)*puVar9;
        }
        puStack_b8 = puVar9;
        puVar9 = puVar7;
        cVar2 = *(char *)((longlong)puVar7 + 0x19);
      }
      if ((puStack_b8 == puVar1) || (iVar3 < *(int *)(puStack_b8 + 4))) {
        puStack_b8 = puVar1;
      }
      if (puStack_b8 == puVar1) {
        cVar2 = FUN_18057a5b0(4);
        if (cVar2 != '\0') {
          uVar6 = FUN_18057a310();
          pcStack_c0 = (char *)CONCAT44(pcStack_c0._4_4_,iVar3);
          uStack_c8 = 0x4d1;
          FUN_18057a4b0(uVar6,4,&UNK_1807cd220,&UNK_1807cd4d0);
        }
      }
      else {
        iVar3 = FUN_1806b8120(puStack_b8[5],iVar3,param_3,param_4);
        if ((iVar3 != 0) && (cVar2 = FUN_18057a5b0(4), cVar2 != '\0')) {
          uVar6 = FUN_18057a310();
          uStack_c8 = 0x4d8;
          pcStack_c0 = param_2;
          FUN_18057a4b0(uVar6,4,&UNK_1807cd4f8,&UNK_1807cd4d0);
        }
      }
      if (0xf < uStack_70) {
        __3_YAXPEAX_Z(CONCAT71(uStack_87,uStack_88));
      }
      uStack_70 = 0xf;
      uStack_78 = 0;
      uStack_88 = 0;
      if (0xf < uStack_50) {
        __3_YAXPEAX_Z(CONCAT71(uStack_67,uStack_68));
      }
      uStack_50 = 0xf;
      uStack_58 = 0;
      uStack_68 = 0;
    }
  }
  else {
    cVar2 = FUN_18057a5b0(4);
    if (cVar2 != '\0') {
      uVar6 = FUN_18057a310();
      uStack_c8 = 0x4bf;
code_r0x00018059ee07:
      pcStack_c0 = param_2;
      FUN_18057a4b0(uVar6,4,&UNK_1807cd4b0,&UNK_1807cd4d0);
    }
  }
  if (0xf < uStack_90) {
    __3_YAXPEAX_Z(CONCAT71(uStack_a7,uStack_a8));
  }
code_r0x00018059ee41:
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_e8);
  return;
}

