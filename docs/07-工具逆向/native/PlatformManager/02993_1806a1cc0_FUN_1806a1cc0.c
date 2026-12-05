
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806a1cc0(longlong param_1)

{
  longlong *plVar1;
  int *piVar2;
  byte bVar3;
  longlong lVar4;
  longlong *plVar5;
  ulonglong uVar6;
  char cVar7;
  undefined1 uVar8;
  int iVar9;
  uint uVar10;
  undefined8 uVar11;
  undefined1 *puVar12;
  undefined1 *puVar13;
  undefined2 *puVar14;
  undefined1 **ppuVar15;
  ulonglong uVar16;
  undefined1 auStack_158 [32];
  undefined4 uStack_138;
  undefined1 *puStack_130;
  undefined *puStack_128;
  undefined8 *puStack_120;
  undefined8 uStack_118;
  undefined1 *puStack_110;
  undefined1 auStack_108 [16];
  undefined8 uStack_f8;
  undefined8 uStack_f0;
  undefined1 auStack_e8 [16];
  undefined8 uStack_d8;
  undefined8 uStack_d0;
  undefined1 *puStack_c8;
  undefined8 uStack_c0;
  undefined1 uStack_b8;
  undefined7 uStack_b7;
  ulonglong uStack_a8;
  ulonglong uStack_a0;
  undefined1 uStack_98;
  undefined7 uStack_97;
  ulonglong uStack_88;
  ulonglong uStack_80;
  undefined2 uStack_78;
  undefined6 uStack_76;
  undefined8 uStack_68;
  ulonglong uStack_60;
  undefined1 uStack_58;
  undefined7 uStack_57;
  undefined8 uStack_48;
  ulonglong uStack_40;
  ulonglong uStack_38;
  
  uStack_c0 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_158;
  uStack_60 = 7;
  uStack_68 = 0;
  uStack_78 = 0;
  iVar9 = FUN_18058ea10(&uStack_78);
  if (iVar9 != 0) {
    cVar7 = FUN_18057a5b0(4);
    if (cVar7 != '\0') {
      uVar11 = FUN_18057a310();
      uStack_138 = 0x1e1;
      FUN_18057a4b0(uVar11,4,&UNK_1807cb4b8,&UNK_1807eb240);
    }
    goto code_r0x0001806a210a;
  }
  puStack_128 = &UNK_1807ebe48;
  puStack_120 = (undefined8 *)0x0;
  uStack_118 = 0;
  puStack_120 = (undefined8 *)FUN_1806a5a40();
  puVar14 = &uStack_78;
  if (7 < uStack_60) {
    puVar14 = (undefined2 *)CONCAT62(uStack_76,uStack_78);
  }
  iVar9 = FUN_1806a64f0(&puStack_128,puVar14);
  if (iVar9 == 0) {
    uStack_a0 = 0xf;
    uStack_a8 = 0;
    uStack_b8 = 0;
    FUN_180577de0(&uStack_b8,&UNK_1807c90ad,0);
    uStack_40 = 0xf;
    uStack_48 = 0;
    uStack_58 = 0;
    FUN_180577de0(&uStack_58,&UNK_1807eb188,0xd);
    uVar10 = 0;
    uVar8 = 0;
    puStack_110 = auStack_108;
    uStack_f0 = 0xf;
    uStack_f8 = 0;
    auStack_108[0] = 0;
    FUN_180577f30(auStack_108,&uStack_b8,0,0xffffffffffffffff);
    uStack_d0 = 0xf;
    uStack_d8 = 0;
    auStack_e8[0] = 0;
    FUN_180577f30(auStack_e8,&uStack_58,0,0xffffffffffffffff);
    FUN_1806a6c10(&puStack_128,&uStack_98,auStack_e8,auStack_108);
    uVar6 = uStack_a8;
    puVar13 = &uStack_b8;
    if (0xf < uStack_a0) {
      puVar13 = (undefined1 *)CONCAT71(uStack_b7,uStack_b8);
    }
    puVar12 = &uStack_98;
    if (0xf < uStack_80) {
      puVar12 = (undefined1 *)CONCAT71(uStack_97,uStack_98);
    }
    uVar16 = uStack_a8;
    if (uStack_88 < uStack_a8) {
      uVar16 = uStack_88;
    }
    if (uVar16 != 0) {
      uVar10 = func_0x00018074660a(puVar12,puVar13);
    }
    if (uVar10 == 0) {
      if (uVar6 <= uStack_88) {
        uVar10 = (uint)(uStack_88 != uVar6);
        goto code_r0x0001806a1eef;
      }
code_r0x0001806a205f:
      puVar13 = &uStack_98;
      if (0xf < uStack_80) {
        puVar13 = (undefined1 *)CONCAT71(uStack_97,uStack_98);
      }
      uVar8 = atoi(puVar13);
    }
    else {
code_r0x0001806a1eef:
      if (uVar10 != 0) goto code_r0x0001806a205f;
      if ((uRam00000001808793b0 & 1) == 0) {
        uRam00000001808793b0 = uRam00000001808793b0 | 1;
        uRam0000000180879360 = 1;
        lRam0000000180879368 = 0;
        plRam0000000180879370 = (longlong *)0x0;
        uRam0000000180879378 = 0;
        uRam0000000180879380 = 0;
        uRam0000000180879388 = 0;
        uRam0000000180879390 = 0;
        uRam0000000180879398 = 0;
        uRam00000001808793a0 = 0;
        FUN_180745c88(&UNK_18075e4e0);
      }
      plVar5 = plRam0000000180879370;
      lVar4 = lRam0000000180879368;
      if (plRam0000000180879370 != (longlong *)0x0) {
        LOCK();
        *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
        UNLOCK();
      }
      if (lVar4 == 0) {
        if (plVar5 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar5 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar5)(plVar5);
            LOCK();
            piVar2 = (int *)((longlong)plVar5 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar5 + 8))(plVar5);
            }
          }
        }
      }
      else {
        iVar9 = *(int *)(lVar4 + 0x40);
        if (plVar5 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar5 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar5)(plVar5);
            LOCK();
            piVar2 = (int *)((longlong)plVar5 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar5 + 8))(plVar5);
            }
          }
        }
        if (iVar9 < 5) {
          puVar13 = &uStack_58;
          if (0xf < uStack_40) {
            puVar13 = (undefined1 *)CONCAT71(uStack_57,uStack_58);
          }
          if ((uRam00000001808793b0 & 1) == 0) {
            uRam00000001808793b0 = uRam00000001808793b0 | 1;
            uRam0000000180879360 = 1;
            lRam0000000180879368 = 0;
            plRam0000000180879370 = (longlong *)0x0;
            uRam0000000180879378 = 0;
            uRam0000000180879380 = 0;
            uRam0000000180879388 = 0;
            uRam0000000180879390 = 0;
            uRam0000000180879398 = 0;
            uRam00000001808793a0 = 0;
            FUN_180745c88(&UNK_18075e4e0);
          }
          uStack_138 = 0x1f5;
          puStack_130 = puVar13;
          FUN_18057a4b0(0x180879360,4,&UNK_1807d56b0,&UNK_1807eb240);
        }
      }
    }
    *(undefined1 *)(param_1 + 0xb0) = uVar8;
    if (0xf < uStack_80) {
      __3_YAXPEAX_Z(CONCAT71(uStack_97,uStack_98));
    }
    uStack_80 = 0xf;
    uStack_88 = 0;
    uStack_98 = 0;
    if (0xf < uStack_40) {
      __3_YAXPEAX_Z(CONCAT71(uStack_57,uStack_58));
    }
    uStack_40 = 0xf;
    uStack_48 = 0;
    uStack_58 = 0;
    if (0xf < uStack_a0) {
      __3_YAXPEAX_Z(CONCAT71(uStack_b7,uStack_b8));
    }
    uStack_a0 = 0xf;
    uStack_a8 = 0;
    uStack_b8 = 0;
    ppuVar15 = &puStack_c8;
  }
  else {
    cVar7 = FUN_18057a5b0(4);
    if (cVar7 != '\0') {
      uVar11 = FUN_18057a310();
      uStack_138 = 0x1e9;
      FUN_18057a4b0(uVar11,4,&UNK_1807dda60,&UNK_1807eb240);
    }
    ppuVar15 = &puStack_110;
  }
  puStack_128 = &UNK_1807ebe48;
  FUN_1806a52f0(&puStack_120,ppuVar15,*puStack_120,puStack_120);
  __3_YAXPEAX_Z(puStack_120);
code_r0x0001806a210a:
  if (7 < uStack_60) {
    __3_YAXPEAX_Z(CONCAT62(uStack_76,uStack_78));
  }
  cVar7 = FUN_18057a5b0(2);
  if (cVar7 != '\0') {
    bVar3 = *(byte *)(param_1 + 0xb0);
    uVar11 = FUN_18057a310();
    puStack_130 = (undefined1 *)CONCAT44(puStack_130._4_4_,(uint)bVar3);
    uStack_138 = 0x202;
    FUN_18057a4b0(uVar11,2,&UNK_1807eb168,&UNK_1807eb240);
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_158);
  return;
}

