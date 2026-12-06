
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805d87c0(undefined8 param_1,longlong *param_2,longlong *param_3)

{
  int *piVar1;
  int iVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  code *pcVar5;
  char cVar6;
  int iVar7;
  undefined8 uVar8;
  longlong *plVar9;
  longlong *plVar10;
  longlong *plVar11;
  longlong lVar12;
  longlong *plVar13;
  longlong lVar14;
  longlong lVar15;
  longlong lVar16;
  bool bVar17;
  undefined4 extraout_XMM0_Da;
  undefined4 uVar18;
  undefined4 extraout_XMM0_Da_00;
  undefined4 extraout_XMM0_Da_01;
  undefined1 auStack_178 [32];
  undefined4 uStack_158;
  int iStack_150;
  longlong *plStack_148;
  longlong lStack_140;
  longlong *plStack_138;
  longlong lStack_130;
  longlong *plStack_128;
  longlong lStack_120;
  longlong *plStack_118;
  undefined8 uStack_110;
  longlong *plStack_108;
  undefined8 uStack_100;
  undefined8 uStack_f8;
  undefined4 uStack_f0;
  undefined4 uStack_ec;
  undefined4 uStack_e8;
  undefined4 uStack_e4;
  undefined8 auStack_e0 [2];
  undefined8 uStack_d0;
  undefined8 uStack_c8;
  undefined8 auStack_c0 [2];
  undefined8 uStack_b0;
  undefined8 uStack_a8;
  undefined1 auStack_a0 [16];
  undefined8 uStack_90;
  undefined8 uStack_88;
  undefined1 auStack_80 [16];
  undefined8 uStack_70;
  undefined8 uStack_68;
  undefined8 auStack_60 [2];
  undefined8 uStack_50;
  undefined8 uStack_48;
  ulonglong uStack_38;
  
  uStack_100 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_178;
  plStack_118 = param_3;
  uStack_110 = param_1;
  plStack_108 = param_2;
  cVar6 = FUN_18057a5b0(1);
  uVar18 = extraout_XMM0_Da;
  if (cVar6 != '\0') {
    uVar8 = FUN_18057a310();
    uStack_158 = 0x68f;
    uVar18 = FUN_18057a4b0(uVar8,1,&UNK_1807d6530,&UNK_1807d63d0);
  }
  lVar15 = 0;
  lStack_120 = 0;
  plVar9 = (longlong *)FUN_1805a1a20(uVar18,0,0);
  lVar14 = 0;
  lStack_130 = 0;
  plStack_128 = plVar9;
  plVar10 = (longlong *)FUN_1805a1a20(extraout_XMM0_Da_00,0,0);
  lVar16 = 0;
  lStack_140 = 0;
  plStack_138 = plVar10;
  plVar11 = (longlong *)FUN_1805a1a20(extraout_XMM0_Da_01,0,0);
  param_2 = (longlong *)*param_2;
  plVar13 = (longlong *)*param_2;
  bVar17 = plVar13 == param_2;
  plStack_148 = plVar11;
  while (uVar8 = uStack_110, !bVar17) {
    if ((int)plVar13[2] == 2) {
      lVar12 = FUN_1805a3050(param_2,plVar9);
      if (lVar15 == 0x147ae147ae147ad) {
        __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
        pcVar5 = (code *)swi(3);
        (*pcVar5)();
        return;
      }
      lVar15 = lVar15 + 1;
      plVar9[1] = lVar12;
      lStack_120 = lVar15;
    }
    else if ((int)plVar13[2] == 0x14) {
      lVar12 = FUN_1805a3050(param_2,plVar10);
      if (lVar14 == 0x147ae147ae147ad) {
        __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
        pcVar5 = (code *)swi(3);
        (*pcVar5)();
        return;
      }
      lVar14 = lVar14 + 1;
      plVar10[1] = lVar12;
      lStack_130 = lVar14;
    }
    else {
      lVar12 = FUN_1805a3050(param_2,plVar11);
      if (lVar16 == 0x147ae147ae147ad) {
        __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
        pcVar5 = (code *)swi(3);
        (*pcVar5)();
        return;
      }
      lVar16 = lVar16 + 1;
      plVar11[1] = lVar12;
      lStack_140 = lVar16;
    }
    param_2 = *(longlong **)(lVar12 + 8);
    *param_2 = lVar12;
    plVar13 = (longlong *)*plVar13;
    bVar17 = plVar13 == (longlong *)*plStack_108;
  }
  iVar7 = FUN_1805e4cd0(uStack_110,&plStack_128);
  if (iVar7 == 0) {
    iVar7 = FUN_1805ebd90(uVar8,&plStack_138);
    if (iVar7 == 0) {
      puVar3 = (undefined8 *)*plStack_118;
      for (puVar4 = (undefined8 *)*puVar3; puVar4 != puVar3; puVar4 = (undefined8 *)*puVar4) {
        uStack_c8 = 0xf;
        uStack_d0 = 0;
        auStack_e0[0]._0_1_ = 0;
        uStack_a8 = 0xf;
        uStack_b0 = 0;
        auStack_c0[0]._0_1_ = 0;
        uStack_88 = 0xf;
        uStack_90 = 0;
        auStack_a0[0] = 0;
        uStack_68 = 0xf;
        uStack_70 = 0;
        auStack_80[0] = 0;
        uStack_48 = 0xf;
        uStack_50 = 0;
        auStack_60[0]._0_1_ = 0;
        uStack_f8 = 0;
        uStack_f0 = 0;
        uStack_e4 = 0xffffffff;
        FUN_180577de0(auStack_e0,&UNK_1807c90ad,0);
        FUN_180577de0(auStack_c0,&UNK_1807c90ad,0);
        FUN_180577de0(auStack_a0,&UNK_1807c90ad,0);
        FUN_180577de0(auStack_80,&UNK_1807c90ad,0);
        uStack_ec = 1;
        uStack_e8 = 1;
        uVar18 = FUN_180577de0(auStack_60,&UNK_1807c90ad,0);
        uStack_e4 = *(undefined4 *)(puVar4 + 2);
        uStack_f8 = CONCAT44(uStack_f8._4_4_,*(undefined4 *)((longlong)puVar4 + 0x14));
        if (auStack_e0 != puVar4 + 4) {
          uVar18 = FUN_180577f30(auStack_e0,puVar4 + 4,0,0xffffffffffffffff);
        }
        if (auStack_c0 != puVar4 + 8) {
          uVar18 = FUN_180577f30(auStack_c0,puVar4 + 8,0,0xffffffffffffffff);
        }
        uStack_f0 = 10999;
        if ((*(int *)(puVar4 + 3) == 100000) || (*(int *)(puVar4 + 3) - 0x18a88U < 4000)) {
          uStack_f0 = 100000;
        }
        if (auStack_60 != puVar4 + 0xc) {
          uVar18 = FUN_180577f30(auStack_60,puVar4 + 0xc,0,0xffffffffffffffff);
        }
        lVar14 = FUN_1805a3050(uVar18,plVar11,plVar11[1],&uStack_f8);
        if (lVar16 == 0x147ae147ae147ad) {
          __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
          break;
        }
        lVar16 = lVar16 + 1;
        plVar11[1] = lVar14;
        **(longlong **)(lVar14 + 8) = lVar14;
        lStack_140 = lVar16;
        FUN_18059dba0(&uStack_f8);
      }
      iVar7 = FUN_1805df580(uVar8,&plStack_148);
      plVar13 = plStack_148;
      if (iVar7 == 0) {
        plVar11 = (longlong *)*plStack_148;
        *plStack_148 = (longlong)plStack_148;
        plStack_148[1] = (longlong)plStack_148;
        while (plVar11 != plVar13) {
          plVar10 = (longlong *)*plVar11;
          FUN_18059dba0(plVar11 + 2);
          __3_YAXPEAX_Z(plVar11);
          plVar11 = plVar10;
        }
        __3_YAXPEAX_Z(plVar13);
        plVar11 = plStack_138;
        plVar13 = (longlong *)*plStack_138;
        *plStack_138 = (longlong)plStack_138;
        plStack_138[1] = (longlong)plStack_138;
        while (plVar13 != plVar11) {
          plVar10 = (longlong *)*plVar13;
          FUN_18059dba0(plVar13 + 2);
          __3_YAXPEAX_Z(plVar13);
          plVar13 = plVar10;
        }
        __3_YAXPEAX_Z(plVar11);
        plVar11 = plStack_128;
        plVar13 = (longlong *)*plStack_128;
        *plStack_128 = (longlong)plStack_128;
        plStack_128[1] = (longlong)plStack_128;
        while (plVar13 != plVar11) {
          plVar10 = (longlong *)*plVar13;
          FUN_18059dba0(plVar13 + 2);
          __3_YAXPEAX_Z(plVar13);
          plVar13 = plVar10;
        }
      }
      else {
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
        plVar13 = plRam0000000180879370;
        lVar16 = lRam0000000180879368;
        if (plRam0000000180879370 != (longlong *)0x0) {
          LOCK();
          *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
          UNLOCK();
        }
        if (lVar16 == 0) {
          if (plVar13 != (longlong *)0x0) {
            LOCK();
            plVar11 = plVar13 + 1;
            *(int *)plVar11 = (int)*plVar11 + -1;
            UNLOCK();
            if ((int)*plVar11 == 0) {
              (**(code **)*plVar13)(plVar13);
              LOCK();
              piVar1 = (int *)((longlong)plVar13 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plVar13 + 8))(plVar13);
              }
            }
          }
        }
        else {
          iVar2 = *(int *)(lVar16 + 0x40);
          if (plVar13 != (longlong *)0x0) {
            LOCK();
            plVar11 = plVar13 + 1;
            *(int *)plVar11 = (int)*plVar11 + -1;
            UNLOCK();
            if ((int)*plVar11 == 0) {
              (**(code **)*plVar13)(plVar13);
              LOCK();
              piVar1 = (int *)((longlong)plVar13 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plVar13 + 8))(plVar13);
              }
            }
          }
          if (iVar2 < 5) {
            uVar8 = FUN_18057a310();
            uStack_158 = 0x6cf;
            iStack_150 = iVar7;
            FUN_18057a4b0(uVar8,4,&UNK_1807d64a8,&UNK_1807d63d0);
          }
        }
        plVar11 = plStack_148;
        plVar13 = (longlong *)*plStack_148;
        *plStack_148 = (longlong)plStack_148;
        plStack_148[1] = (longlong)plStack_148;
        while (plVar13 != plVar11) {
          plVar10 = (longlong *)*plVar13;
          FUN_18059dba0(plVar13 + 2);
          __3_YAXPEAX_Z(plVar13);
          plVar13 = plVar10;
        }
        __3_YAXPEAX_Z(plVar11);
        plVar11 = plStack_138;
        plVar13 = (longlong *)*plStack_138;
        *plStack_138 = (longlong)plStack_138;
        plStack_138[1] = (longlong)plStack_138;
        while (plVar13 != plVar11) {
          plVar10 = (longlong *)*plVar13;
          FUN_18059dba0(plVar13 + 2);
          __3_YAXPEAX_Z(plVar13);
          plVar13 = plVar10;
        }
        __3_YAXPEAX_Z(plVar11);
        plVar11 = plStack_128;
        plVar13 = (longlong *)*plStack_128;
        *plStack_128 = (longlong)plStack_128;
        plStack_128[1] = (longlong)plStack_128;
        while (plVar13 != plVar11) {
          plVar10 = (longlong *)*plVar13;
          FUN_18059dba0(plVar13 + 2);
          __3_YAXPEAX_Z(plVar13);
          plVar13 = plVar10;
        }
      }
    }
    else {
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
      plVar13 = plRam0000000180879370;
      lVar16 = lRam0000000180879368;
      if (plRam0000000180879370 != (longlong *)0x0) {
        LOCK();
        *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
        UNLOCK();
        plVar11 = plStack_148;
      }
      if (lVar16 == 0) {
        if (plVar13 != (longlong *)0x0) {
          LOCK();
          plVar10 = plVar13 + 1;
          *(int *)plVar10 = (int)*plVar10 + -1;
          UNLOCK();
          plVar11 = plStack_148;
          if ((int)*plVar10 == 0) {
            (**(code **)*plVar13)(plVar13);
            LOCK();
            piVar1 = (int *)((longlong)plVar13 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            plVar11 = plStack_148;
            if (*piVar1 == 0) {
              (**(code **)(*plVar13 + 8))(plVar13);
              plVar11 = plStack_148;
            }
          }
        }
      }
      else {
        iVar2 = *(int *)(lVar16 + 0x40);
        if (plVar13 != (longlong *)0x0) {
          LOCK();
          plVar11 = plVar13 + 1;
          *(int *)plVar11 = (int)*plVar11 + -1;
          UNLOCK();
          if ((int)*plVar11 == 0) {
            (**(code **)*plVar13)(plVar13);
            LOCK();
            piVar1 = (int *)((longlong)plVar13 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (*piVar1 == 0) {
              (**(code **)(*plVar13 + 8))(plVar13);
            }
          }
        }
        plVar11 = plStack_148;
        if (iVar2 < 5) {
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
          uStack_158 = 0x6b5;
          iStack_150 = iVar7;
          FUN_18057a4b0(0x180879360,4,&UNK_1807d64d8,&UNK_1807d63d0);
          plVar11 = plStack_148;
        }
      }
      plVar13 = (longlong *)*plVar11;
      *plVar11 = (longlong)plVar11;
      plVar11[1] = (longlong)plVar11;
      while (plVar13 != plVar11) {
        plVar10 = (longlong *)*plVar13;
        FUN_18059dba0(plVar13 + 2);
        __3_YAXPEAX_Z(plVar13);
        plVar13 = plVar10;
      }
      __3_YAXPEAX_Z(plVar11);
      plVar11 = plStack_138;
      plVar13 = (longlong *)*plStack_138;
      *plStack_138 = (longlong)plStack_138;
      plStack_138[1] = (longlong)plStack_138;
      while (plVar13 != plVar11) {
        plVar10 = (longlong *)*plVar13;
        FUN_18059dba0(plVar13 + 2);
        __3_YAXPEAX_Z(plVar13);
        plVar13 = plVar10;
      }
      __3_YAXPEAX_Z(plVar11);
      plVar11 = plStack_128;
      plVar13 = (longlong *)*plStack_128;
      *plStack_128 = (longlong)plStack_128;
      plStack_128[1] = (longlong)plStack_128;
      while (plVar13 != plVar11) {
        plVar10 = (longlong *)*plVar13;
        FUN_18059dba0(plVar13 + 2);
        __3_YAXPEAX_Z(plVar13);
        plVar13 = plVar10;
      }
    }
  }
  else {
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
    plVar13 = plRam0000000180879370;
    lVar16 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
      plVar11 = plStack_148;
      plVar10 = plStack_138;
    }
    if (lVar16 == 0) {
      if (plVar13 != (longlong *)0x0) {
        LOCK();
        plVar9 = plVar13 + 1;
        *(int *)plVar9 = (int)*plVar9 + -1;
        UNLOCK();
        plVar11 = plStack_148;
        plVar10 = plStack_138;
        if ((int)*plVar9 == 0) {
          (**(code **)*plVar13)(plVar13);
          LOCK();
          piVar1 = (int *)((longlong)plVar13 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          plVar11 = plStack_148;
          plVar10 = plStack_138;
          if (*piVar1 == 0) {
            (**(code **)(*plVar13 + 8))(plVar13);
            plVar11 = plStack_148;
            plVar10 = plStack_138;
          }
        }
      }
    }
    else {
      iVar2 = *(int *)(lVar16 + 0x40);
      if (plVar13 != (longlong *)0x0) {
        LOCK();
        plVar11 = plVar13 + 1;
        *(int *)plVar11 = (int)*plVar11 + -1;
        UNLOCK();
        if ((int)*plVar11 == 0) {
          (**(code **)*plVar13)(plVar13);
          LOCK();
          piVar1 = (int *)((longlong)plVar13 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar13 + 8))(plVar13);
          }
        }
      }
      plVar11 = plStack_148;
      plVar10 = plStack_138;
      if (iVar2 < 5) {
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
        uStack_158 = 0x6ad;
        iStack_150 = iVar7;
        FUN_18057a4b0(0x180879360,4,&UNK_1807d6508,&UNK_1807d63d0);
        plVar11 = plStack_148;
        plVar10 = plStack_138;
      }
    }
    plVar13 = (longlong *)*plVar11;
    *plVar11 = (longlong)plVar11;
    plVar11[1] = (longlong)plVar11;
    while (plVar13 != plVar11) {
      plVar9 = (longlong *)*plVar13;
      FUN_18059dba0(plVar13 + 2);
      __3_YAXPEAX_Z(plVar13);
      plVar13 = plVar9;
    }
    __3_YAXPEAX_Z(plVar11);
    plVar13 = (longlong *)*plVar10;
    *plVar10 = (longlong)plVar10;
    plVar10[1] = (longlong)plVar10;
    while (plVar13 != plVar10) {
      plVar11 = (longlong *)*plVar13;
      FUN_18059dba0(plVar13 + 2);
      __3_YAXPEAX_Z(plVar13);
      plVar13 = plVar11;
    }
    __3_YAXPEAX_Z(plVar10);
    plVar11 = plStack_128;
    plVar13 = (longlong *)*plStack_128;
    *plStack_128 = (longlong)plStack_128;
    plStack_128[1] = (longlong)plStack_128;
    while (plVar13 != plVar11) {
      plVar10 = (longlong *)*plVar13;
      FUN_18059dba0(plVar13 + 2);
      __3_YAXPEAX_Z(plVar13);
      plVar13 = plVar10;
    }
  }
  __3_YAXPEAX_Z(plVar11);
  cVar6 = FUN_18057a5b0(1);
  if (cVar6 != '\0') {
    uVar8 = FUN_18057a310();
    uStack_158 = 0x6d4;
    FUN_18057a4b0(uVar8,1,&UNK_1807d65f0,&UNK_1807d63d0);
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_178);
  return;
}

