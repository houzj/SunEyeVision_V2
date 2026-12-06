
/* WARNING: Removing unreachable block (ram,0x00018059c3f8) */
/* WARNING: Removing unreachable block (ram,0x00018059c400) */
/* WARNING: Removing unreachable block (ram,0x00018059c409) */
/* WARNING: Removing unreachable block (ram,0x00018059c42e) */
/* WARNING: Removing unreachable block (ram,0x00018059c438) */
/* WARNING: Removing unreachable block (ram,0x00018059c43e) */
/* WARNING: Removing unreachable block (ram,0x00018059c44b) */
/* WARNING: Removing unreachable block (ram,0x00018059c413) */
/* WARNING: Removing unreachable block (ram,0x00018059c420) */
/* WARNING: Removing unreachable block (ram,0x00018059c42c) */
/* WARNING: Removing unreachable block (ram,0x00018059c44e) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18059bf40(longlong param_1,undefined8 *param_2,undefined8 param_3)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  longlong *plVar4;
  longlong lVar5;
  char cVar6;
  int iVar7;
  undefined8 uVar8;
  undefined8 *puVar9;
  longlong lVar10;
  longlong *plVar11;
  undefined4 extraout_XMM0_Da;
  undefined4 uVar12;
  undefined4 extraout_XMM0_Da_00;
  undefined1 auStack_d8 [32];
  undefined8 *puStack_b8;
  int iStack_b0;
  longlong lStack_a8;
  undefined8 uStack_a0;
  longlong lStack_98;
  undefined8 uStack_90;
  undefined8 uStack_88;
  undefined8 *puStack_78;
  undefined *puStack_70;
  ulonglong uStack_68;
  undefined8 uStack_60;
  longlong lStack_58;
  undefined8 uStack_50;
  int *piStack_48;
  ulonglong uStack_40;
  
  uStack_88 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_d8;
  lVar10 = 0;
  lStack_a8 = 0;
  uStack_a0 = 0;
  puStack_78 = param_2;
  lStack_a8 = FUN_1805a1d40();
  lStack_98 = 0;
  uStack_90 = 0;
  puVar9 = (undefined8 *)(param_1 + 0x30);
  if (0xf < *(ulonglong *)(param_1 + 0x48)) {
    puVar9 = (undefined8 *)*puVar9;
  }
  uVar8 = func_0x000180577f10(param_2);
  puStack_b8 = &uStack_90;
  iVar7 = FUN_1806b97c0(uVar8,puVar9,&UNK_1807cd0b8,&lStack_98);
  if (iVar7 == 0) {
    puStack_70 = &UNK_1807c5d10;
    uStack_68 = 0;
    lStack_58 = 0;
    uStack_50 = 0;
    piStack_48 = (int *)0x0;
    uStack_60 = 0;
    uVar12 = extraout_XMM0_Da;
    if ((uRam0000000180976944 & 1) == 0) {
      uRam0000000180976944 = uRam0000000180976944 | 1;
      puRam0000000180976948 = &UNK_1807ecd40;
      uRam0000000180976950 = 0;
      uRam0000000180976958 = 0;
      uVar12 = FUN_180745c88(FUN_18075fac0);
    }
    lVar5 = lStack_98;
    iVar7 = FUN_1806b3240(uVar12,lStack_98,uStack_90,&puStack_70);
    uVar12 = extraout_XMM0_Da_00;
    if (lVar5 != 0) {
      uVar12 = ___V_YAXPEAX_Z(lVar5);
      lStack_98 = 0;
    }
    if (iVar7 == 0) {
      if ((uRam0000000180976944 & 1) == 0) {
        uRam0000000180976944 = uRam0000000180976944 | 1;
        puRam0000000180976948 = &UNK_1807ecd40;
        uRam0000000180976950 = 0;
        uRam0000000180976958 = 0;
        uVar12 = FUN_180745c88(FUN_18075fac0);
      }
      iVar7 = FUN_1806b42c0(uVar12,&puStack_70,&lStack_a8,param_3);
      if (iVar7 == 0) {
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
        plVar11 = plRam0000000180879370;
        lVar5 = lRam0000000180879368;
        if (plRam0000000180879370 != (longlong *)0x0) {
          LOCK();
          *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
          UNLOCK();
        }
        if (lVar5 == 0) {
          if (plVar11 != (longlong *)0x0) {
            LOCK();
            plVar3 = plVar11 + 1;
            *(int *)plVar3 = (int)*plVar3 + -1;
            UNLOCK();
            if ((int)*plVar3 == 0) {
              (**(code **)*plVar11)(plVar11);
              LOCK();
              piVar2 = (int *)((longlong)plVar11 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plVar11 + 8))(plVar11);
              }
            }
          }
        }
        else {
          iVar7 = *(int *)(lVar5 + 0x40);
          if (plVar11 != (longlong *)0x0) {
            LOCK();
            plVar3 = plVar11 + 1;
            *(int *)plVar3 = (int)*plVar3 + -1;
            UNLOCK();
            if ((int)*plVar3 == 0) {
              (**(code **)*plVar11)(plVar11);
              LOCK();
              piVar2 = (int *)((longlong)plVar11 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plVar11 + 8))(plVar11);
              }
            }
          }
          if (iVar7 < 3) {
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
            puStack_b8 = (undefined8 *)CONCAT44(puStack_b8._4_4_,0x32e);
            FUN_18057a4b0(0x180879360,2,&UNK_1807cd128,&UNK_1807cd090);
          }
        }
        piVar2 = piStack_48;
        puStack_70 = &UNK_1807c5d10;
        if ((piStack_48 != (int *)0x0) && (lStack_58 == 0)) {
          iVar7 = *piStack_48;
          if (0 < (longlong)iVar7) {
            do {
              puVar9 = *(undefined8 **)(piVar2 + lVar10 * 2 + 2);
              if (puVar9 != (undefined8 *)0x0) {
                (**(code **)*puVar9)(puVar9,1);
              }
              lVar10 = lVar10 + 1;
            } while (lVar10 < iVar7);
          }
          ___V_YAXPEAX_Z(piStack_48);
        }
        piStack_48 = (int *)0x0;
        if ((((uStack_68 & 1) != 0) &&
            (plVar11 = (longlong *)(uStack_68 & 0xfffffffffffffffe), plVar11[1] == 0)) &&
           (plVar11 != (longlong *)0x0)) {
          if (*plVar11 != 0) {
            FUN_1806f69a0(plVar11);
          }
          __3_YAXPEAX_Z(plVar11);
        }
      }
      else {
        cVar6 = FUN_18057a5b0(4);
        if (cVar6 != '\0') {
          uVar8 = FUN_18057a310();
          puStack_b8 = (undefined8 *)CONCAT44(puStack_b8._4_4_,0x32a);
          FUN_18057a4b0(uVar8,4,&UNK_1807cd150,&UNK_1807cd090);
        }
        puStack_70 = &UNK_1807c5d10;
        FUN_180578c10(&lStack_58);
        FUN_1805714c0(&uStack_68);
      }
    }
    else {
      cVar6 = FUN_18057a5b0(4);
      if (cVar6 != '\0') {
        uVar8 = FUN_18057a310();
        puStack_b8 = (undefined8 *)CONCAT44(puStack_b8._4_4_,0x323);
        FUN_18057a4b0(uVar8,4,&UNK_1807cd0c8,&UNK_1807cd090);
      }
      puStack_70 = &UNK_1807c5d10;
      FUN_180578c10(&lStack_58);
      FUN_1805714c0(&uStack_68);
    }
  }
  else {
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      uVar8 = FUN_18057a310();
      puStack_b8 = (undefined8 *)CONCAT44(puStack_b8._4_4_,0x31a);
      iStack_b0 = iVar7;
      FUN_18057a4b0(uVar8,4,&UNK_1807cd0f0,&UNK_1807cd090);
    }
  }
  if (lStack_98 != 0) {
    ___V_YAXPEAX_Z(lStack_98);
  }
  cVar6 = *(char *)((longlong)*(longlong **)(lStack_a8 + 8) + 0x19);
  plVar11 = *(longlong **)(lStack_a8 + 8);
  while (cVar6 == '\0') {
    FUN_1805a19a0(&lStack_a8,plVar11[2]);
    plVar3 = (longlong *)*plVar11;
    plVar4 = (longlong *)plVar11[6];
    if (plVar4 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar4 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plVar4)(plVar4);
        LOCK();
        piVar2 = (int *)((longlong)plVar4 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plVar4 + 8))(plVar4);
        }
      }
    }
    __3_YAXPEAX_Z(plVar11);
    plVar11 = plVar3;
    cVar6 = *(char *)((longlong)plVar3 + 0x19);
  }
  *(longlong *)(lStack_a8 + 8) = lStack_a8;
  *(longlong *)lStack_a8 = lStack_a8;
  *(longlong *)(lStack_a8 + 0x10) = lStack_a8;
  uStack_a0 = 0;
  __3_YAXPEAX_Z(lStack_a8);
  if (0xf < (ulonglong)param_2[3]) {
    __3_YAXPEAX_Z(*param_2);
  }
  param_2[3] = 0xf;
  param_2[2] = 0;
  *(undefined1 *)param_2 = 0;
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_d8);
  return;
}

