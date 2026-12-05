
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806206c0(undefined8 param_1,longlong param_2,int param_3,longlong *param_4,
                  longlong param_5)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  longlong lVar4;
  char cVar5;
  undefined4 uVar6;
  undefined8 *puVar7;
  int iVar8;
  longlong lVar9;
  longlong lVar10;
  uint uVar12;
  longlong *plVar14;
  ulonglong uVar15;
  undefined *puVar16;
  undefined1 auStack_98 [32];
  longlong lStack_78;
  longlong lStack_70;
  undefined8 uStack_68;
  char acStack_60 [48];
  ulonglong uStack_30;
  longlong lVar11;
  ulonglong uVar13;
  
  uStack_68 = 0xfffffffffffffffe;
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_98;
  if ((param_2 != 0) && (0 < param_3)) {
    cVar5 = FUN_18057a5b0();
    uVar13 = 0;
    if (cVar5 != '\0') {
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
      lStack_78 = CONCAT44(lStack_78._4_4_,0x1093);
      lStack_70 = param_2;
      FUN_18057a4b0(0x180879360,0,&UNK_1807e0220,&UNK_1807e0290);
    }
    acStack_60[0x20] = '\0';
    acStack_60[0x21] = '\0';
    acStack_60[0x22] = '\0';
    acStack_60[0x23] = '\0';
    acStack_60[0x24] = '\0';
    acStack_60[0x25] = '\0';
    acStack_60[0x26] = '\0';
    acStack_60[0x27] = '\0';
    acStack_60[0x28] = '\0';
    acStack_60[0x29] = '\0';
    acStack_60[0x2a] = '\0';
    acStack_60[0x2b] = '\0';
    acStack_60[0x2c] = '\0';
    acStack_60[0x2d] = '\0';
    acStack_60[0x2e] = '\0';
    acStack_60[0x2f] = '\0';
    puVar7 = (undefined8 *)*param_4;
    if (0xf < (ulonglong)puVar7[3]) {
      puVar7 = (undefined8 *)*puVar7;
    }
    lVar9 = -1;
    do {
      lVar9 = lVar9 + 1;
    } while (*(char *)((longlong)puVar7 + lVar9) != '\0');
    iVar8 = (int)lVar9 + 1;
    uVar15 = uVar13;
code_r0x0001806207c5:
    if ((int)uVar13 + iVar8 < param_3) {
      cVar5 = *(char *)(uVar15 + param_2 + (longlong)iVar8);
      if (cVar5 != '-') goto code_r0x0001806207df;
      uVar6 = atoi();
      lVar9 = *(longlong *)(*param_4 + 0x10);
      lVar11 = -1;
      do {
        lVar10 = lVar11 + 1;
        lVar4 = lVar11 + 0x21;
        lVar11 = lVar10;
      } while (acStack_60[lVar4] != '\0');
      if ((uRam000000018087957c & 1) == 0) {
        uRam000000018087957c = uRam000000018087957c | 1;
        FUN_1805d2e40();
        FUN_180745c88(&UNK_18075ec30);
      }
      lStack_78 = param_5;
      iVar8 = FUN_1805db1c0(0x180879580,uVar6,param_2 + lVar9 + lVar10 + 2,
                            ((param_3 - (int)lVar10) - (int)lVar9) + -2);
      if (*(longlong *)(param_5 + 0x10) != 0) goto code_r0x000180620cb0;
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
      plVar14 = plRam0000000180879370;
      lVar9 = lRam0000000180879368;
      if (plRam0000000180879370 != (longlong *)0x0) {
        LOCK();
        *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
        UNLOCK();
      }
      if (lVar9 == 0) {
        if (plVar14 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar14 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar14)(plVar14);
            LOCK();
            piVar2 = (int *)((longlong)plVar14 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar14 + 8))(plVar14);
            }
          }
        }
      }
      else {
        iVar3 = *(int *)(lVar9 + 0x40);
        if (plVar14 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar14 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar14)(plVar14);
            LOCK();
            piVar2 = (int *)((longlong)plVar14 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar14 + 8))(plVar14);
            }
          }
        }
        if (iVar3 < 5) {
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
          lStack_70 = CONCAT44(lStack_70._4_4_,iVar8);
          lStack_78 = CONCAT44(lStack_78._4_4_,0x10b1);
          FUN_18057a4b0(0x180879360,4,&UNK_1807e0318,&UNK_1807e0290);
        }
      }
      if (iVar8 == 0) goto code_r0x000180620cb0;
      goto code_r0x000180620c4a;
    }
    goto code_r0x0001806209df;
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
  plVar14 = plRam0000000180879370;
  lVar9 = lRam0000000180879368;
  if (plRam0000000180879370 != (longlong *)0x0) {
    LOCK();
    *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
    UNLOCK();
  }
  if (lVar9 == 0) goto code_r0x000180620b62;
  iVar8 = *(int *)(lVar9 + 0x40);
  if (plVar14 != (longlong *)0x0) {
    LOCK();
    plVar1 = plVar14 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*plVar14)(plVar14);
      LOCK();
      piVar2 = (int *)((longlong)plVar14 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plVar14 + 8))(plVar14);
      }
    }
  }
  if (4 < iVar8) goto code_r0x000180620c45;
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
  lStack_78 = CONCAT44(lStack_78._4_4_,0x108e);
  puVar16 = &UNK_1807e0250;
code_r0x000180620c2d:
  FUN_18057a4b0(0x180879360,4,puVar16,&UNK_1807e0290);
code_r0x000180620c45:
  iVar8 = -0x1ffffef7;
code_r0x000180620c4a:
  lVar9 = 0;
  acStack_60[0] = '\0';
  acStack_60[1] = '\0';
  acStack_60[2] = '\0';
  acStack_60[3] = '\0';
  acStack_60[4] = '\0';
  acStack_60[5] = '\0';
  acStack_60[6] = '\0';
  acStack_60[7] = '\0';
  acStack_60[8] = '\0';
  acStack_60[9] = '\0';
  acStack_60[10] = '\0';
  acStack_60[0xb] = '\0';
  acStack_60[0xc] = '\0';
  acStack_60[0xd] = '\0';
  acStack_60[0xe] = '\0';
  acStack_60[0xf] = '\0';
  acStack_60[0x10] = '\0';
  acStack_60[0x11] = '\0';
  acStack_60[0x12] = '\0';
  acStack_60[0x13] = '\0';
  acStack_60[0x14] = '\0';
  acStack_60[0x15] = '\0';
  acStack_60[0x16] = '\0';
  acStack_60[0x17] = '\0';
  acStack_60[0x18] = '\0';
  acStack_60[0x19] = '\0';
  acStack_60[0x1a] = '\0';
  acStack_60[0x1b] = '\0';
  acStack_60[0x1c] = '\0';
  acStack_60[0x1d] = '\0';
  acStack_60[0x1e] = '\0';
  acStack_60[0x1f] = 0;
  _snprintf(acStack_60,0x1f,&UNK_1807d7c04,iVar8);
  if (acStack_60[0] != '\0') {
    lVar11 = -1;
    do {
      lVar9 = lVar11 + 1;
      lVar4 = lVar11 + 1;
      lVar11 = lVar9;
    } while (acStack_60[lVar4] != '\0');
  }
  FUN_180577de0(param_5,acStack_60,lVar9);
code_r0x000180620cb0:
  FUN_180745b60(uStack_30 ^ (ulonglong)auStack_98);
  return;
code_r0x0001806207df:
  acStack_60[uVar15 + 0x20] = cVar5;
  uVar12 = (int)uVar13 + 1;
  uVar13 = (ulonglong)uVar12;
  uVar15 = uVar15 + 1;
  if (0xf < uVar12) goto code_r0x0001806209df;
  goto code_r0x0001806207c5;
code_r0x0001806209df:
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
  plVar14 = plRam0000000180879370;
  lVar9 = lRam0000000180879368;
  if (plRam0000000180879370 != (longlong *)0x0) {
    LOCK();
    *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
    UNLOCK();
  }
  if (lVar9 == 0) {
code_r0x000180620b62:
    if (plVar14 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar14 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plVar14)(plVar14);
        LOCK();
        piVar2 = (int *)((longlong)plVar14 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plVar14 + 8))(plVar14);
        }
      }
    }
    goto code_r0x000180620c45;
  }
  iVar8 = *(int *)(lVar9 + 0x40);
  if (plVar14 != (longlong *)0x0) {
    LOCK();
    plVar1 = plVar14 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*plVar14)(plVar14);
      LOCK();
      piVar2 = (int *)((longlong)plVar14 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plVar14 + 8))(plVar14);
      }
    }
  }
  if (4 < iVar8) goto code_r0x000180620c45;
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
  lStack_78 = CONCAT44(lStack_78._4_4_,0x10a5);
  puVar16 = &UNK_1807e01f0;
  goto code_r0x000180620c2d;
}

