
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18059ddf0(longlong *param_1,longlong *param_2)

{
  int *piVar1;
  longlong *plVar2;
  longlong *plVar3;
  code *pcVar4;
  char cVar5;
  int iVar6;
  longlong *plVar7;
  longlong *plVar8;
  undefined8 uVar9;
  longlong lVar10;
  undefined1 *puVar11;
  longlong *plVar12;
  longlong lVar13;
  undefined4 extraout_XMM0_Da;
  undefined4 uVar14;
  undefined1 auStack_b8 [32];
  longlong *plStack_98;
  undefined *puStack_90;
  longlong *plStack_88;
  longlong lStack_80;
  longlong lStack_78;
  longlong *plStack_70;
  longlong *plStack_68;
  undefined8 uStack_60;
  undefined8 uStack_58;
  undefined1 uStack_50;
  undefined7 uStack_4f;
  undefined8 uStack_40;
  ulonglong uStack_38;
  ulonglong uStack_30;
  
  uStack_58 = 0xfffffffffffffffe;
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_b8;
  lVar13 = 0;
  uStack_60 = 0;
  plVar7 = (longlong *)FUN_18058c5d0(param_1,0,0);
  lStack_80 = 0;
  plStack_68 = plVar7;
  plVar8 = (longlong *)FUN_18058c5d0(extraout_XMM0_Da,0,0);
  plVar12 = *(longlong **)*param_2;
  plStack_88 = plVar8;
  if (plVar12 != (longlong *)*param_2) {
    do {
      uVar9 = (**(code **)(*param_1 + 0x60))(param_1);
      uVar14 = FUN_1806985d0(uVar9,&lStack_78,*(undefined4 *)((longlong)plVar12 + 0x24));
      if (lStack_78 == 0) {
        cVar5 = FUN_18057a5b0(4);
        if (cVar5 != '\0') {
          if ((uRam00000001808793b0 & 1) == 0) {
            uRam00000001808793b0 = uRam00000001808793b0 | 1;
            uRam0000000180879360 = 1;
            uRam0000000180879368 = 0;
            uRam0000000180879370 = 0;
            uRam0000000180879378 = 0;
            uRam0000000180879380 = 0;
            uRam0000000180879388 = 0;
            uRam0000000180879390 = 0;
            uRam0000000180879398 = 0;
            uRam00000001808793a0 = 0;
            FUN_180745c88(&UNK_18075e4e0);
          }
          puStack_90 = &UNK_1807cd2d8;
          plStack_98 = (longlong *)CONCAT44(plStack_98._4_4_,0x426);
          FUN_18057a4b0(0x180879360,4,&UNK_1807cc748,&UNK_1807cd358);
        }
        plVar12 = plStack_70;
        plVar7 = plStack_68;
        if (plStack_70 != (longlong *)0x0) {
          LOCK();
          plVar3 = plStack_70 + 1;
          *(int *)plVar3 = (int)*plVar3 + -1;
          UNLOCK();
          plVar8 = plStack_88;
          if ((int)*plVar3 == 0) {
            (**(code **)*plStack_70)(plStack_70);
            LOCK();
            piVar1 = (int *)((longlong)plVar12 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            plVar7 = plStack_68;
            plVar8 = plStack_88;
            if (*piVar1 == 0) {
              (**(code **)(*plStack_70 + 8))();
              plVar7 = plStack_68;
              plVar8 = plStack_88;
            }
          }
        }
        goto code_r0x00018059e1a7;
      }
      lVar10 = FUN_1805a39d0(uVar14,plVar8,plVar8[1],&lStack_78);
      plVar7 = plStack_70;
      if (lVar13 == 0x7fffffffffffffe) {
        __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
        pcVar4 = (code *)swi(3);
        (*pcVar4)();
        return;
      }
      lStack_80 = lVar13 + 1;
      plVar8[1] = lVar10;
      **(longlong **)(lVar10 + 8) = lVar10;
      if (plStack_70 != (longlong *)0x0) {
        LOCK();
        plVar3 = plStack_70 + 1;
        *(int *)plVar3 = (int)*plVar3 + -1;
        UNLOCK();
        plVar8 = plStack_88;
        if ((int)*plVar3 == 0) {
          (**(code **)*plStack_70)(plStack_70);
          LOCK();
          piVar1 = (int *)((longlong)plVar7 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          plVar8 = plStack_88;
          if (*piVar1 == 0) {
            (**(code **)(*plStack_70 + 8))();
            plVar8 = plStack_88;
          }
        }
      }
      plVar12 = (longlong *)*plVar12;
      plVar7 = plStack_68;
      lVar13 = lStack_80;
    } while (plVar12 != (longlong *)*param_2);
  }
  uStack_38 = 0xf;
  uStack_40 = 0;
  uStack_50 = 0;
  uVar14 = FUN_180577de0(&uStack_50,&UNK_1807c90ad,0);
  if ((uRam0000000180976944 & 1) == 0) {
    uRam0000000180976944 = uRam0000000180976944 | 1;
    puRam0000000180976948 = &UNK_1807ecd40;
    uRam0000000180976950 = 0;
    uRam0000000180976958 = 0;
    uVar14 = FUN_180745c88(FUN_18075fac0);
  }
  iVar6 = FUN_1806b35d0(uVar14,&plStack_68,&plStack_88,&uStack_50);
  if (iVar6 == 0) {
    plVar12 = param_1 + 0x19;
    if (0xf < (ulonglong)param_1[0x1c]) {
      plVar12 = (longlong *)*plVar12;
    }
    puVar11 = &uStack_50;
    if (0xf < uStack_38) {
      puVar11 = (undefined1 *)CONCAT71(uStack_4f,uStack_50);
    }
    plStack_98 = param_1 + 0x18;
    iVar6 = FUN_18058b5b0(puVar11,uStack_40,plVar12,param_1 + 0x17);
    if ((iVar6 != 0) && (cVar5 = FUN_18057a5b0(4), cVar5 != '\0')) {
      uVar9 = FUN_18057a310();
      plStack_98 = (longlong *)CONCAT44(plStack_98._4_4_,0x437);
      FUN_18057a4b0(uVar9,4,&UNK_1807cd3a8,&UNK_1807cd358);
    }
  }
  else {
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      if ((uRam00000001808793b0 & 1) == 0) {
        uRam00000001808793b0 = uRam00000001808793b0 | 1;
        uRam0000000180879360 = 1;
        uRam0000000180879368 = 0;
        uRam0000000180879370 = 0;
        uRam0000000180879378 = 0;
        uRam0000000180879380 = 0;
        uRam0000000180879388 = 0;
        uRam0000000180879390 = 0;
        uRam0000000180879398 = 0;
        uRam00000001808793a0 = 0;
        FUN_180745c88(&UNK_18075e4e0);
      }
      plStack_98 = (longlong *)CONCAT44(plStack_98._4_4_,0x42f);
      FUN_18057a4b0(0x180879360,4,&UNK_1807cd330,&UNK_1807cd358);
    }
  }
  if (0xf < uStack_38) {
    __3_YAXPEAX_Z(CONCAT71(uStack_4f,uStack_50));
  }
  uStack_38 = 0xf;
  uStack_40 = 0;
  uStack_50 = 0;
code_r0x00018059e1a7:
  plVar12 = (longlong *)*plVar8;
  *plVar8 = (longlong)plVar8;
  plVar8[1] = (longlong)plVar8;
  if (plVar12 != plVar8) {
    do {
      plVar3 = (longlong *)*plVar12;
      plVar7 = (longlong *)plVar12[3];
      if (plVar7 != (longlong *)0x0) {
        LOCK();
        plVar2 = plVar7 + 1;
        *(int *)plVar2 = (int)*plVar2 + -1;
        UNLOCK();
        plVar8 = plStack_88;
        if ((int)*plVar2 == 0) {
          (**(code **)*plVar7)(plVar7);
          LOCK();
          piVar1 = (int *)((longlong)plVar7 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          plVar8 = plStack_88;
          if (*piVar1 == 0) {
            (**(code **)(*plVar7 + 8))(plVar7);
            plVar8 = plStack_88;
          }
        }
      }
      __3_YAXPEAX_Z(plVar12);
      plVar7 = plStack_68;
      plVar12 = plVar3;
    } while (plVar3 != plVar8);
  }
  __3_YAXPEAX_Z(plVar8);
  plVar12 = (longlong *)*plVar7;
  *plVar7 = (longlong)plVar7;
  plVar7[1] = (longlong)plVar7;
  if (plVar12 != plVar7) {
    do {
      plVar8 = (longlong *)*plVar12;
      plVar3 = (longlong *)plVar12[3];
      if (plVar3 != (longlong *)0x0) {
        LOCK();
        plVar2 = plVar3 + 1;
        *(int *)plVar2 = (int)*plVar2 + -1;
        UNLOCK();
        plVar7 = plStack_68;
        if ((int)*plVar2 == 0) {
          (**(code **)*plVar3)(plVar3);
          LOCK();
          piVar1 = (int *)((longlong)plVar3 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          plVar7 = plStack_68;
          if (*piVar1 == 0) {
            (**(code **)(*plVar3 + 8))(plVar3);
            plVar7 = plStack_68;
          }
        }
      }
      __3_YAXPEAX_Z(plVar12);
      plVar12 = plVar8;
    } while (plVar8 != plVar7);
  }
  __3_YAXPEAX_Z(plVar7);
  FUN_180745b60(uStack_30 ^ (ulonglong)auStack_b8);
  return;
}

