
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805ddf00(longlong param_1,int param_2,char *param_3,int param_4)

{
  longlong *plVar1;
  int *piVar2;
  undefined4 uVar3;
  longlong *plVar4;
  char cVar5;
  int iVar6;
  undefined8 uVar7;
  undefined1 *puVar8;
  longlong lVar9;
  undefined1 auStack_138 [32];
  undefined1 *puStack_118;
  undefined *puStack_110;
  char *pcStack_108;
  longlong *plStack_f8;
  longlong *plStack_f0;
  undefined *puStack_e8;
  undefined *puStack_e0;
  undefined8 uStack_d8;
  undefined1 uStack_d0;
  undefined7 uStack_cf;
  undefined8 uStack_c0;
  ulonglong uStack_b8;
  undefined1 uStack_b0;
  undefined7 uStack_af;
  undefined8 uStack_a0;
  ulonglong uStack_98;
  undefined1 uStack_90;
  undefined7 uStack_8f;
  undefined8 uStack_80;
  ulonglong uStack_78;
  undefined1 uStack_70;
  undefined7 uStack_6f;
  undefined8 uStack_60;
  ulonglong uStack_58;
  ulonglong uStack_50;
  
  uStack_d8 = 0xfffffffffffffffe;
  uStack_50 = _DAT_1808559e0 ^ (ulonglong)auStack_138;
  if ((param_3 == (char *)0x0) || (param_4 < 1)) {
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar7 = FUN_18057a310();
      puStack_118 = (undefined1 *)CONCAT44(puStack_118._4_4_,0xde8);
      FUN_18057a4b0(uVar7,4,&UNK_1807d74c0,&UNK_1807d74d8);
    }
    goto code_r0x0001805de2f4;
  }
  if ((param_2 - 0x18a88U < 4000) || (param_2 - 110000U < 10000)) {
    puStack_e0 = &UNK_1807ea270;
    uStack_58 = 0xf;
    lVar9 = 0;
    uStack_60 = 0;
    uStack_70 = 0;
    if (*param_3 != '\0') {
      lVar9 = -1;
      do {
        lVar9 = lVar9 + 1;
      } while (param_3[lVar9] != '\0');
    }
    FUN_180577de0(&uStack_70,param_3,lVar9);
    cVar5 = FUN_18069c9c0(&puStack_e0,param_2,&uStack_70);
    if (0xf < uStack_58) {
      __3_YAXPEAX_Z(CONCAT71(uStack_6f,uStack_70));
    }
    if (cVar5 != '\0') {
      cVar5 = FUN_18057a5b0(4);
      if (cVar5 != '\0') {
        uVar7 = FUN_18057a310();
        puStack_110 = (undefined *)CONCAT44(puStack_110._4_4_,param_2);
        puStack_118 = (undefined1 *)CONCAT44(puStack_118._4_4_,0xdf0);
        pcStack_108 = param_3;
        FUN_18057a4b0(uVar7,4,&UNK_1807d7498,&UNK_1807d74d8);
      }
      goto code_r0x0001805de2f4;
    }
  }
  else {
    puStack_e8 = &UNK_1807ea4f0;
    uStack_78 = 0xf;
    lVar9 = 0;
    uStack_80 = 0;
    uStack_90 = 0;
    if (*param_3 != '\0') {
      lVar9 = -1;
      do {
        lVar9 = lVar9 + 1;
      } while (param_3[lVar9] != '\0');
    }
    FUN_180577de0(&uStack_90,param_3,lVar9);
    cVar5 = FUN_18069c9c0(&puStack_e8,param_2,&uStack_90);
    if (0xf < uStack_78) {
      __3_YAXPEAX_Z(CONCAT71(uStack_8f,uStack_90));
    }
    if (cVar5 != '\0') {
      cVar5 = FUN_18057a5b0(4);
      if (cVar5 != '\0') {
        uVar7 = FUN_18057a310();
        puStack_110 = (undefined *)CONCAT44(puStack_110._4_4_,param_2);
        puStack_118 = (undefined1 *)CONCAT44(puStack_118._4_4_,0xdf9);
        pcStack_108 = param_3;
        FUN_18057a4b0(uVar7,4,&UNK_1807d7498,&UNK_1807d74d8);
      }
      goto code_r0x0001805de2f4;
    }
  }
  FUN_1805d6520(param_1,&plStack_f8,param_2);
  if (plStack_f8 == (longlong *)0x0) {
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar7 = FUN_18057a310();
      puStack_110 = (undefined *)CONCAT44(puStack_110._4_4_,param_2);
      puStack_118 = (undefined1 *)CONCAT44(puStack_118._4_4_,0xe02);
      FUN_18057a4b0(uVar7,4,&UNK_1807d7458,&UNK_1807d74d8);
    }
  }
  else {
    (**(code **)(*plStack_f8 + 0xf8))(plStack_f8,param_3,param_4);
    LOCK();
    *(int *)(param_1 + 0x7d420) = *(int *)(param_1 + 0x7d420) + 1;
    UNLOCK();
    uVar3 = *(undefined4 *)(param_1 + 0x7d420);
    uStack_b8 = 0xf;
    uStack_c0 = 0;
    uStack_d0 = 0;
    if (param_2 - 20000U < 1000) {
code_r0x0001805de1e9:
      uStack_98 = 0xf;
      uStack_a0 = 0;
      uStack_b0 = 0;
      FUN_180577de0(&uStack_b0,&UNK_1807c90ad,0);
      puVar8 = &uStack_d0;
      if (0xf < uStack_b8) {
        puVar8 = (undefined1 *)CONCAT71(uStack_cf,uStack_d0);
      }
      puStack_110 = (undefined *)((ulonglong)puStack_110 & 0xffffffffffffff00);
      puStack_118 = &uStack_b0;
      FUN_1805de710(param_1,puVar8,uStack_c0,uVar3);
      if (0xf < uStack_98) {
        __3_YAXPEAX_Z(CONCAT71(uStack_af,uStack_b0));
      }
      uStack_98 = 0xf;
      uStack_a0 = 0;
      uStack_b0 = 0;
    }
    else {
      puStack_118 = &uStack_d0;
      iVar6 = FUN_1806699b0();
      if (iVar6 == 0) goto code_r0x0001805de1e9;
      cVar5 = FUN_18057a5b0(4);
      if (cVar5 != '\0') {
        uVar7 = FUN_18057a310();
        puStack_110 = &UNK_1807d75a0;
        puStack_118 = (undefined1 *)CONCAT44(puStack_118._4_4_,0xe14);
        FUN_18057a4b0(uVar7,4,&UNK_1807cc748,&UNK_1807d74d8);
      }
    }
    if (0xf < uStack_b8) {
      __3_YAXPEAX_Z(CONCAT71(uStack_cf,uStack_d0));
    }
    uStack_b8 = 0xf;
    uStack_c0 = 0;
    uStack_d0 = 0;
  }
  plVar4 = plStack_f0;
  if (plStack_f0 != (longlong *)0x0) {
    LOCK();
    plVar1 = plStack_f0 + 1;
    lVar9 = *plVar1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)lVar9 == 1) {
      (**(code **)*plStack_f0)(plStack_f0);
      LOCK();
      piVar2 = (int *)((longlong)plVar4 + 0xc);
      iVar6 = *piVar2;
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (iVar6 == 1) {
        (**(code **)(*plStack_f0 + 8))();
      }
    }
  }
code_r0x0001805de2f4:
  FUN_180745b60(uStack_50 ^ (ulonglong)auStack_138);
  return;
}

