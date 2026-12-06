
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806586b0(undefined8 param_1,undefined4 param_2,undefined8 *param_3,undefined8 param_4,
                  undefined8 param_5)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  longlong *plVar4;
  char cVar5;
  int iVar6;
  undefined8 uVar7;
  undefined8 *puVar8;
  undefined1 auStack_1f8 [32];
  undefined4 uStack_1d8;
  undefined4 uStack_1d0;
  undefined8 *puStack_1c8;
  char acStack_1b8 [8];
  longlong *plStack_1b0;
  longlong *plStack_1a8;
  undefined4 uStack_1a0;
  undefined4 uStack_19c;
  undefined8 uStack_198;
  undefined4 uStack_190;
  undefined4 uStack_18c;
  undefined8 *puStack_188;
  undefined *puStack_180;
  code *pcStack_178;
  undefined1 uStack_170;
  undefined *puStack_168;
  code *pcStack_160;
  undefined1 uStack_158;
  undefined8 uStack_150;
  undefined *puStack_148;
  undefined8 uStack_140;
  ulonglong uStack_138;
  undefined **ppuStack_130;
  undefined8 *apuStack_128 [2];
  undefined *puStack_118;
  undefined8 uStack_110;
  uint uStack_108;
  undefined4 uStack_104;
  undefined4 uStack_100;
  undefined4 uStack_fc;
  undefined8 *puStack_f8;
  undefined8 *puStack_f0;
  undefined8 *puStack_e8;
  undefined8 *puStack_e0;
  undefined4 uStack_d8;
  undefined1 uStack_c8;
  undefined7 uStack_c7;
  undefined8 uStack_b8;
  ulonglong uStack_b0;
  undefined8 auStack_a8 [3];
  ulonglong uStack_90;
  undefined8 auStack_88 [3];
  ulonglong uStack_70;
  undefined8 auStack_68 [3];
  ulonglong uStack_50;
  ulonglong uStack_48;
  
  uStack_150 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_1f8;
  uStack_198 = param_5;
  uStack_b0 = 0xf;
  uStack_b8 = 0;
  uStack_c8 = 0;
  FUN_180577de0(&uStack_c8,&UNK_1807c90ad,0);
  iVar6 = FUN_18058b450(param_4,&uStack_c8);
  if (iVar6 == 0) {
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    FUN_1805d6520(0x180879580,&plStack_1b0,param_2);
    if (plStack_1b0 == (longlong *)0x0) {
      cVar5 = FUN_18057a5b0(4);
      if (cVar5 != '\0') {
        if (0xf < (ulonglong)param_3[3]) {
          param_3 = (undefined8 *)*param_3;
        }
        uVar7 = FUN_18057a310();
        uStack_1d8 = 0x2a;
        uStack_1d0 = param_2;
        puStack_1c8 = param_3;
        FUN_18057a4b0(uVar7,4,&UNK_1807e62c8,&UNK_1807e6278);
      }
      plVar4 = plStack_1a8;
      if (plStack_1a8 != (longlong *)0x0) {
        LOCK();
        plVar1 = plStack_1a8 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plStack_1a8)(plStack_1a8);
          LOCK();
          piVar2 = (int *)((longlong)plVar4 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plStack_1a8 + 8))();
          }
        }
      }
      if (0xf < uStack_b0) {
        __3_YAXPEAX_Z(CONCAT71(uStack_c7,uStack_c8));
      }
      goto code_r0x000180658e8c;
    }
    puStack_148 = &UNK_1807c6120;
    uStack_140 = 0;
    if (lRam000000018085ce38 != 2) {
      puStack_180 = &UNK_180761e68;
      pcStack_178 = FUN_1806ef5c0;
      uStack_170 = 0;
      FUN_1806c0250(0x18085ce38,&puStack_180);
      func_0x0001806e5570(&puStack_180);
    }
    uStack_138 = 0;
    ppuStack_130 = (undefined **)0x0;
    apuStack_128[0] = puRam000000018085ce30;
    puStack_118 = &UNK_1807c5b70;
    uStack_110 = 0;
    if (lRam000000018085ce38 != 2) {
      puStack_168 = &UNK_180761e68;
      pcStack_160 = FUN_1806ef5c0;
      uStack_158 = 0;
      FUN_1806c0250(0x18085ce38,&puStack_168);
      func_0x0001806e5570(&puStack_168);
    }
    uStack_104 = 0;
    uStack_fc = 0;
    puStack_f8 = puRam000000018085ce30;
    puStack_f0 = puRam000000018085ce30;
    puStack_e8 = puRam000000018085ce30;
    uStack_d8 = 0;
    puStack_e0 = (undefined8 *)0x0;
    uStack_108 = 1;
    uStack_18c = 3;
    uStack_100 = param_2;
    puVar8 = (undefined8 *)(**(code **)(*plStack_1b0 + 0x78))(plStack_1b0,auStack_a8,&uStack_18c);
    if (0xf < (ulonglong)puVar8[3]) {
      puVar8 = (undefined8 *)*puVar8;
    }
    uStack_fc = atoi(puVar8);
    uStack_108 = uStack_108 | 2;
    if (0xf < uStack_90) {
      __3_YAXPEAX_Z(auStack_a8[0]);
    }
    uStack_108 = uStack_108 | 8;
    if (puStack_f0 == puRam000000018085ce30) {
      FUN_180571410(&puStack_f0,param_3);
    }
    else if (puStack_f0 != param_3) {
      FUN_180577f30(puStack_f0,param_3,0,0xffffffffffffffff);
    }
    uStack_190 = 2;
    puVar8 = (undefined8 *)(**(code **)(*plStack_1b0 + 0x78))(plStack_1b0,auStack_88,&uStack_190);
    uStack_108 = uStack_108 | 4;
    if (puStack_f8 == puRam000000018085ce30) {
      FUN_180571410(&puStack_f8,puVar8);
    }
    else if (puStack_f8 != puVar8) {
      FUN_180577f30(puStack_f8,puVar8,0,0xffffffffffffffff);
    }
    if (0xf < uStack_70) {
      __3_YAXPEAX_Z(auStack_88[0]);
    }
    puVar8 = (undefined8 *)FUN_1806560b0(plStack_1b0,auStack_68);
    uStack_108 = uStack_108 | 0x10;
    if (puStack_e8 == puRam000000018085ce30) {
      FUN_180571410(&puStack_e8,puVar8);
    }
    else if (puStack_e8 != puVar8) {
      FUN_180577f30(puStack_e8,puVar8,0,0xffffffffffffffff);
    }
    if (0xf < uStack_50) {
      __3_YAXPEAX_Z(auStack_68[0]);
    }
    uStack_1a0 = 1;
    uStack_19c = 1;
    (**(code **)(*plStack_1b0 + 0x110))(plStack_1b0,&uStack_1a0,&uStack_19c);
    uStack_108 = uStack_108 | 0x20;
    uStack_d8 = uStack_1a0;
    acStack_1b8[0] = '\0';
    puVar8 = (undefined8 *)(**(code **)(*plStack_1b0 + 0x30))(plStack_1b0,acStack_1b8);
    puStack_188 = puVar8;
    if (puVar8 == (undefined8 *)0x0) {
      cVar5 = FUN_18057a5b0(4);
      if (cVar5 != '\0') {
        uVar7 = FUN_18057a310();
        uStack_1d8 = 0x3e;
        FUN_18057a4b0(uVar7,4,&UNK_1807e63b0,&UNK_1807e6278);
      }
      FUN_180574200(&puStack_118);
      puStack_148 = &UNK_1807c6120;
      FUN_1805713a0(apuStack_128,puRam000000018085ce30);
      if ((&puStack_148 != ppuRam0000000180879170) && (ppuStack_130 != (undefined **)0x0)) {
        (**(code **)*ppuStack_130)(ppuStack_130,1);
      }
      FUN_1805714c0(&uStack_140);
      plVar4 = plStack_1a8;
      puStack_148 = &UNK_18076cc70;
      if (plStack_1a8 != (longlong *)0x0) {
        LOCK();
        plVar1 = plStack_1a8 + 1;
        lVar3 = *plVar1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)lVar3 == 1) {
          (**(code **)*plStack_1a8)(plStack_1a8);
          LOCK();
          piVar2 = (int *)((longlong)plVar4 + 0xc);
          iVar6 = *piVar2;
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (iVar6 == 1) {
            (**(code **)(*plStack_1a8 + 8))();
          }
        }
      }
      if (0xf < uStack_b0) {
        __3_YAXPEAX_Z(CONCAT71(uStack_c7,uStack_c8));
      }
      goto code_r0x000180658e8c;
    }
    if (puStack_e0 != (undefined8 *)0x0) {
      (**(code **)*puStack_e0)(puStack_e0,1);
    }
    uStack_108 = uStack_108 | 0x40;
    puStack_e0 = puVar8;
    if (ppuStack_130 != (undefined **)0x0) {
      (**(code **)*ppuStack_130)(ppuStack_130,1);
    }
    ppuStack_130 = &puStack_118;
    uStack_138 = uStack_138 | 3;
    FUN_1806585e0(apuStack_128,puRam000000018085ce30,&uStack_c8);
    cVar5 = FUN_1806f6200(&puStack_148,uStack_198);
    if ((cVar5 == '\0') && (cVar5 = FUN_18057a5b0(4), cVar5 != '\0')) {
      uVar7 = FUN_18057a310();
      uStack_1d8 = 0x4b;
      FUN_18057a4b0(uVar7,4,&UNK_1807e63c8,&UNK_1807e6278);
    }
    ppuStack_130 = (undefined **)0x0;
    uStack_138 = uStack_138 & 0xfffffffffffffffc;
    if (apuStack_128[0] != puRam000000018085ce30) {
      apuStack_128[0] = puRam000000018085ce30;
    }
    uStack_108 = uStack_108 & 0xffffffbf;
    puStack_e0 = (undefined8 *)0x0;
    if (acStack_1b8[0] != '\0') {
      (**(code **)*puVar8)(puVar8,1);
    }
    FUN_180574200(&puStack_118);
    puStack_148 = &UNK_1807c6120;
    FUN_1805713a0(apuStack_128,puRam000000018085ce30);
    if ((&puStack_148 != ppuRam0000000180879170) && (ppuStack_130 != (undefined **)0x0)) {
      (**(code **)*ppuStack_130)(ppuStack_130,1);
    }
    FUN_1805714c0(&uStack_140);
    plVar4 = plStack_1a8;
    puStack_148 = &UNK_18076cc70;
    if (plStack_1a8 != (longlong *)0x0) {
      LOCK();
      plVar1 = plStack_1a8 + 1;
      lVar3 = *plVar1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)lVar3 == 1) {
        (**(code **)*plStack_1a8)(plStack_1a8);
        LOCK();
        piVar2 = (int *)((longlong)plVar4 + 0xc);
        iVar6 = *piVar2;
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (iVar6 == 1) {
          (**(code **)(*plStack_1a8 + 8))();
        }
      }
    }
  }
  else {
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar7 = FUN_18057a310();
      uStack_1d8 = 0x23;
      FUN_18057a4b0(uVar7,4,&UNK_1807e62a8,&UNK_1807e6278);
    }
  }
  if (0xf < uStack_b0) {
    __3_YAXPEAX_Z(CONCAT71(uStack_c7,uStack_c8));
  }
code_r0x000180658e8c:
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_1f8);
  return;
}

