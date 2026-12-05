
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805b2790(undefined8 param_1,char *param_2,longlong param_3,undefined8 param_4,
                  longlong *param_5,undefined8 *param_6)

{
  char cVar1;
  int iVar2;
  int iVar3;
  longlong lVar4;
  longlong lVar5;
  undefined8 uVar6;
  undefined1 *puVar7;
  undefined8 *puVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  undefined *puVar11;
  undefined1 auStack_e8 [32];
  undefined4 uStack_c8;
  undefined8 uStack_c0;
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
  if ((param_2 == (char *)0x0) || (param_3 == 0)) goto code_r0x0001805b2af1;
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
      cVar1 = FUN_18057a5b0(4);
      if (cVar1 != '\0') {
        uVar6 = FUN_18057a310();
        uStack_c8 = 0x64c;
        goto code_r0x0001805b2ab7;
      }
    }
    else {
      FUN_1805815f0(&uStack_a8,&uStack_68,1,lVar4 + -1);
      puVar7 = &uStack_68;
      if (0xf < uStack_50) {
        puVar7 = (undefined1 *)CONCAT71(uStack_67,uStack_68);
      }
      iVar2 = atoi(puVar7);
      FUN_1805815f0(&uStack_a8,&uStack_88,lVar4 + 1,(lVar5 - lVar4) + -1);
      puVar7 = &uStack_88;
      if (0xf < uStack_70) {
        puVar7 = (undefined1 *)CONCAT71(uStack_87,uStack_88);
      }
      iVar3 = atoi(puVar7);
      if (iVar3 == 1) {
        puVar10 = (undefined8 *)*param_5;
        cVar1 = *(char *)((longlong)puVar10[1] + 0x19);
        puStack_b8 = puVar10;
        puVar9 = (undefined8 *)puVar10[1];
        while (cVar1 == '\0') {
          if (*(int *)(puVar9 + 4) < iVar2) {
            puVar8 = (undefined8 *)puVar9[2];
            puVar9 = puStack_b8;
          }
          else {
            puVar8 = (undefined8 *)*puVar9;
          }
          puStack_b8 = puVar9;
          puVar9 = puVar8;
          cVar1 = *(char *)((longlong)puVar8 + 0x19);
        }
        if ((puStack_b8 == puVar10) || (iVar2 < *(int *)(puStack_b8 + 4))) {
          puStack_b8 = puVar10;
        }
        if (puStack_b8 == puVar10) {
          cVar1 = FUN_18057a5b0(4);
          if (cVar1 != '\0') {
            uVar6 = FUN_18057a310();
            uStack_c8 = 0x65b;
            puVar11 = &UNK_1807ce940;
code_r0x0001805b29df:
            uStack_c0 = (char *)CONCAT44(uStack_c0._4_4_,iVar2);
            FUN_18057a4b0(uVar6,4,puVar11,&UNK_1807cf590);
          }
        }
        else {
code_r0x0001805b29f5:
          iVar2 = FUN_1806b8120(puStack_b8[5],iVar2,param_3,param_4);
          if ((iVar2 != 0) && (cVar1 = FUN_18057a5b0(4), cVar1 != '\0')) {
            uVar6 = FUN_18057a310();
            uStack_c8 = 0x66f;
            uStack_c0 = param_2;
            FUN_18057a4b0(uVar6,4,&UNK_1807cd4f8,&UNK_1807cf590);
          }
        }
      }
      else {
        param_6 = (undefined8 *)*param_6;
        cVar1 = *(char *)((longlong)param_6[1] + 0x19);
        puStack_b8 = param_6;
        puVar10 = (undefined8 *)param_6[1];
        while (cVar1 == '\0') {
          if (*(int *)(puVar10 + 4) < iVar2) {
            puVar9 = (undefined8 *)puVar10[2];
            puVar10 = puStack_b8;
          }
          else {
            puVar9 = (undefined8 *)*puVar10;
          }
          puStack_b8 = puVar10;
          puVar10 = puVar9;
          cVar1 = *(char *)((longlong)puVar9 + 0x19);
        }
        if ((puStack_b8 == param_6) || (iVar2 < *(int *)(puStack_b8 + 4))) {
          puStack_b8 = param_6;
        }
        if (puStack_b8 != param_6) goto code_r0x0001805b29f5;
        cVar1 = FUN_18057a5b0(4);
        if (cVar1 != '\0') {
          uVar6 = FUN_18057a310();
          uStack_c8 = 0x666;
          puVar11 = &UNK_1807cd220;
          goto code_r0x0001805b29df;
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
    cVar1 = FUN_18057a5b0(4);
    if (cVar1 != '\0') {
      uVar6 = FUN_18057a310();
      uStack_c8 = 0x646;
code_r0x0001805b2ab7:
      uStack_c0 = param_2;
      FUN_18057a4b0(uVar6,4,&UNK_1807cd4b0,&UNK_1807cf590);
    }
  }
  if (0xf < uStack_90) {
    __3_YAXPEAX_Z(CONCAT71(uStack_a7,uStack_a8));
  }
code_r0x0001805b2af1:
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_e8);
  return;
}

