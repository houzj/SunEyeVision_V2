
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180636e60(longlong param_1,undefined4 param_2,undefined1 *param_3,longlong *param_4)

{
  int *piVar1;
  longlong *plVar2;
  longlong *plVar3;
  code *pcVar4;
  char cVar5;
  int iVar6;
  longlong *plVar7;
  longlong lVar8;
  undefined8 uVar9;
  undefined8 uVar10;
  undefined4 uVar11;
  undefined1 auStack_e8 [32];
  undefined4 uStack_c8;
  undefined *puStack_c0;
  undefined8 uStack_b8;
  undefined4 uStack_a8;
  longlong *plStack_a0;
  undefined8 uStack_98;
  longlong lStack_90;
  longlong lStack_88;
  longlong *plStack_80;
  undefined1 *puStack_78;
  longlong *plStack_70;
  undefined8 uStack_68;
  undefined4 auStack_60 [2];
  undefined1 uStack_58;
  undefined7 uStack_57;
  undefined8 uStack_48;
  ulonglong uStack_40;
  ulonglong uStack_38;
  
  uStack_68 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_e8;
  uStack_98 = 0;
  uStack_a8 = param_2;
  lStack_90 = param_1;
  puStack_78 = param_3;
  plStack_70 = param_4;
  plVar7 = (longlong *)FUN_180596c10(param_1,0,0);
  plStack_a0 = plVar7;
  if ((uRam000000018087957c & 1) == 0) {
    uRam000000018087957c = uRam000000018087957c | 1;
    FUN_1805d2e40();
    FUN_180745c88(&UNK_18075ec30);
  }
  FUN_1805d6520(0x180879580,&lStack_88,uStack_a8);
  if (lStack_88 == 0) {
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
    plVar2 = plRam0000000180879370;
    lVar8 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
      plVar7 = plStack_a0;
    }
    if (lVar8 == 0) {
      if (plVar2 != (longlong *)0x0) {
        LOCK();
        plVar3 = plVar2 + 1;
        *(int *)plVar3 = (int)*plVar3 + -1;
        UNLOCK();
        plVar7 = plStack_a0;
        if ((int)*plVar3 == 0) {
          (**(code **)*plVar2)(plVar2);
          LOCK();
          piVar1 = (int *)((longlong)plVar2 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          plVar7 = plStack_a0;
          if (*piVar1 == 0) {
            (**(code **)(*plVar2 + 8))(plVar2);
            plVar7 = plStack_a0;
          }
        }
      }
    }
    else {
      iVar6 = *(int *)(lVar8 + 0x40);
      if (plVar2 != (longlong *)0x0) {
        LOCK();
        plVar7 = plVar2 + 1;
        *(int *)plVar7 = (int)*plVar7 + -1;
        UNLOCK();
        if ((int)*plVar7 == 0) {
          (**(code **)*plVar2)(plVar2);
          LOCK();
          piVar1 = (int *)((longlong)plVar2 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar2 + 8))(plVar2);
          }
        }
      }
      plVar7 = plStack_a0;
      if (iVar6 < 5) {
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
        puStack_c0 = &UNK_1807e1128;
        uStack_c8 = 0x1e1f;
        FUN_18057a4b0(0x180879360,4,&UNK_1807cc748,&UNK_1807e3398);
        plVar7 = plStack_a0;
      }
    }
    plVar2 = plStack_80;
    if (plStack_80 == (longlong *)0x0) goto code_r0x000180637244;
    LOCK();
    plVar3 = plStack_80 + 1;
    *(int *)plVar3 = (int)*plVar3 + -1;
    UNLOCK();
    plVar7 = plStack_a0;
    if ((int)*plVar3 != 0) goto code_r0x000180637244;
    (**(code **)*plStack_80)(plStack_80);
    LOCK();
    piVar1 = (int *)((longlong)plVar2 + 0xc);
    *piVar1 = *piVar1 + -1;
    iVar6 = *piVar1;
    UNLOCK();
  }
  else {
    iVar6 = FUN_180657da0(lStack_88,param_3,&plStack_a0);
    plVar2 = plStack_70;
    plVar7 = plStack_a0;
    if (iVar6 == 0) {
      for (plVar3 = (longlong *)*plStack_a0; plVar3 != plVar7; plVar3 = (longlong *)*plVar3) {
        FUN_180636e60(lStack_90,(int)plVar3[2],plVar3 + 3,plVar2);
      }
    }
    else {
      lVar8 = FUN_1805820d0(puStack_78,&UNK_1807e3394,0,1);
      if (lVar8 == -1) {
        uStack_40 = 0xf;
        uStack_48 = 0;
        uStack_58 = 0;
        auStack_60[0] = 0xffffffff;
        uVar11 = FUN_180577de0(&uStack_58,&UNK_1807c90ad,0);
        auStack_60[0] = uStack_a8;
        if (&uStack_58 != puStack_78) {
          uVar11 = FUN_180577f30(&uStack_58,puStack_78,0,0xffffffffffffffff);
        }
        lStack_90 = *param_4;
        lVar8 = FUN_1805a3c60(uVar11,lStack_90,*(undefined8 *)(lStack_90 + 8),auStack_60);
        if (param_4[1] == 0x492492492492491) {
          __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
          pcVar4 = (code *)swi(3);
          (*pcVar4)();
          return;
        }
        param_4[1] = param_4[1] + 1;
        *(longlong *)(lStack_90 + 8) = lVar8;
        **(longlong **)(lVar8 + 8) = lVar8;
        cVar5 = FUN_18057a5b0(1);
        if (cVar5 != '\0') {
          uVar9 = func_0x000180577f10(puStack_78);
          uVar10 = FUN_18057a310();
          puStack_c0 = (undefined *)CONCAT44(puStack_c0._4_4_,uStack_a8);
          uStack_c8 = 0x1e31;
          uStack_b8 = uVar9;
          FUN_18057a4b0(uVar10,1,&UNK_1807e3370,&UNK_1807e3398);
        }
        if (0xf < uStack_40) {
          __3_YAXPEAX_Z(CONCAT71(uStack_57,uStack_58));
        }
      }
    }
    plVar2 = plStack_80;
    if (plStack_80 == (longlong *)0x0) goto code_r0x000180637244;
    LOCK();
    plVar7 = plStack_80 + 1;
    lVar8 = *plVar7;
    *(int *)plVar7 = (int)*plVar7 + -1;
    UNLOCK();
    plVar7 = plStack_a0;
    if ((int)lVar8 != 1) goto code_r0x000180637244;
    (**(code **)*plStack_80)(plStack_80);
    LOCK();
    piVar1 = (int *)((longlong)plVar2 + 0xc);
    iVar6 = *piVar1;
    *piVar1 = *piVar1 + -1;
    UNLOCK();
    iVar6 = iVar6 + -1;
  }
  plVar7 = plStack_a0;
  if (iVar6 == 0) {
    (**(code **)(*plStack_80 + 8))();
    plVar7 = plStack_a0;
  }
code_r0x000180637244:
  plVar2 = (longlong *)*plVar7;
  *plVar7 = (longlong)plVar7;
  plVar7[1] = (longlong)plVar7;
  while (plVar2 != plVar7) {
    plVar3 = (longlong *)*plVar2;
    if (0xf < (ulonglong)plVar2[6]) {
      __3_YAXPEAX_Z(plVar2[3]);
    }
    plVar2[6] = 0xf;
    plVar2[5] = 0;
    *(undefined1 *)(plVar2 + 3) = 0;
    __3_YAXPEAX_Z(plVar2);
    plVar2 = plVar3;
  }
  __3_YAXPEAX_Z(plVar7);
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_e8);
  return;
}

