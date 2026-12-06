
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805bd070(longlong param_1,undefined8 param_2)

{
  longlong *plVar1;
  int *piVar2;
  undefined8 *puVar3;
  longlong lVar4;
  char cVar5;
  int iVar6;
  undefined8 uVar7;
  longlong lVar8;
  longlong *plVar9;
  undefined4 extraout_XMM0_Da;
  undefined4 uVar10;
  undefined4 extraout_XMM0_Da_00;
  undefined1 auStack_a8 [32];
  undefined8 *puStack_88;
  int iStack_80;
  longlong lStack_78;
  undefined8 uStack_70;
  undefined8 uStack_68;
  undefined *puStack_60;
  ulonglong auStack_58 [4];
  int *piStack_38;
  ulonglong uStack_30;
  
  uStack_68 = 0xfffffffffffffffe;
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_a8;
  lVar8 = 0;
  lStack_78 = 0;
  uStack_70 = 0;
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
  plVar9 = plRam0000000180879370;
  lVar4 = lRam0000000180879368;
  if (plRam0000000180879370 != (longlong *)0x0) {
    LOCK();
    *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
    UNLOCK();
  }
  if (lVar4 == 0) {
    if (plVar9 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar9 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plVar9)(plVar9);
        LOCK();
        piVar2 = (int *)((longlong)plVar9 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plVar9 + 8))(plVar9);
        }
      }
    }
  }
  else {
    iVar6 = *(int *)(lVar4 + 0x40);
    if (plVar9 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar9 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plVar9)(plVar9);
        LOCK();
        piVar2 = (int *)((longlong)plVar9 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plVar9 + 8))(plVar9);
        }
      }
    }
    if (iVar6 < 3) {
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
      puStack_88 = (undefined8 *)CONCAT44(puStack_88._4_4_,0x878);
      FUN_18057a4b0(0x180879360,2,&UNK_1807cd178,&UNK_1807d1150);
    }
  }
  plVar9 = (longlong *)(param_1 + 0x30);
  if (0xf < *(ulonglong *)(param_1 + 0x48)) {
    plVar9 = (longlong *)*plVar9;
  }
  uVar7 = func_0x000180577f10(param_2);
  puStack_88 = &uStack_70;
  iVar6 = FUN_1806b97c0(uVar7,plVar9,&UNK_1807cb870,&lStack_78);
  if (iVar6 == 0) {
    puStack_60 = &UNK_1807c5d10;
    auStack_58[0] = 0;
    auStack_58[2] = 0;
    auStack_58[3] = 0;
    piStack_38 = (int *)0x0;
    auStack_58[1] = 0;
    uVar10 = extraout_XMM0_Da;
    if ((uRam0000000180976944 & 1) == 0) {
      uRam0000000180976944 = uRam0000000180976944 | 1;
      puRam0000000180976948 = &UNK_1807ecd40;
      uRam0000000180976950 = 0;
      uRam0000000180976958 = 0;
      uVar10 = FUN_180745c88(FUN_18075fac0);
    }
    lVar4 = lStack_78;
    iVar6 = FUN_1806b3240(uVar10,lStack_78,uStack_70,&puStack_60);
    uVar10 = extraout_XMM0_Da_00;
    if (lVar4 != 0) {
      uVar10 = ___V_YAXPEAX_Z(lVar4);
      lStack_78 = 0;
    }
    if (iVar6 == 0) {
      if ((uRam0000000180976944 & 1) == 0) {
        uRam0000000180976944 = uRam0000000180976944 | 1;
        puRam0000000180976948 = &UNK_1807ecd40;
        uRam0000000180976950 = 0;
        uRam0000000180976958 = 0;
        uVar10 = FUN_180745c88(FUN_18075fac0);
      }
      iVar6 = FUN_1806b33f0(uVar10,&puStack_60);
      if (iVar6 == 0) {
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
        plVar9 = plRam0000000180879370;
        lVar4 = lRam0000000180879368;
        if (plRam0000000180879370 != (longlong *)0x0) {
          LOCK();
          *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
          UNLOCK();
        }
        if (lVar4 == 0) {
          if (plVar9 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar9 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*plVar9)(plVar9);
              LOCK();
              piVar2 = (int *)((longlong)plVar9 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plVar9 + 8))(plVar9);
              }
            }
          }
        }
        else {
          iVar6 = *(int *)(lVar4 + 0x40);
          if (plVar9 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar9 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*plVar9)(plVar9);
              LOCK();
              piVar2 = (int *)((longlong)plVar9 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plVar9 + 8))(plVar9);
              }
            }
          }
          if (iVar6 < 3) {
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
            puStack_88 = (undefined8 *)CONCAT44(puStack_88._4_4_,0x895);
            FUN_18057a4b0(0x180879360,2,&UNK_1807cd128,&UNK_1807d1150);
          }
        }
        piVar2 = piStack_38;
        puStack_60 = &UNK_1807c5d10;
        if ((piStack_38 != (int *)0x0) && (auStack_58[2] == 0)) {
          iVar6 = *piStack_38;
          if (0 < (longlong)iVar6) {
            do {
              puVar3 = *(undefined8 **)(piVar2 + lVar8 * 2 + 2);
              if (puVar3 != (undefined8 *)0x0) {
                (**(code **)*puVar3)(puVar3,1);
              }
              lVar8 = lVar8 + 1;
            } while (lVar8 < iVar6);
          }
          ___V_YAXPEAX_Z(piStack_38);
        }
        piStack_38 = (int *)0x0;
        if ((((auStack_58[0] & 1) != 0) &&
            (plVar9 = (longlong *)(auStack_58[0] & 0xfffffffffffffffe), plVar9[1] == 0)) &&
           (plVar9 != (longlong *)0x0)) {
          if (*plVar9 != 0) {
            FUN_1806f69a0(plVar9);
          }
          __3_YAXPEAX_Z(plVar9);
        }
      }
      else {
        cVar5 = FUN_18057a5b0(4);
        if (cVar5 != '\0') {
          uVar7 = FUN_18057a310();
          puStack_88 = (undefined8 *)CONCAT44(puStack_88._4_4_,0x891);
          FUN_18057a4b0(uVar7,4,&UNK_1807d1180,&UNK_1807d1150);
        }
        puStack_60 = &UNK_1807c5d10;
        FUN_180578c10(auStack_58 + 2);
        FUN_1805714c0(auStack_58);
      }
    }
    else {
      cVar5 = FUN_18057a5b0(4);
      if (cVar5 != '\0') {
        uVar7 = FUN_18057a310();
        puStack_88 = (undefined8 *)CONCAT44(puStack_88._4_4_,0x88b);
        FUN_18057a4b0(uVar7,4,&UNK_1807cd0c8,&UNK_1807d1150);
      }
      puStack_60 = &UNK_1807c5d10;
      FUN_180578c10(auStack_58 + 2);
      FUN_1805714c0(auStack_58);
    }
  }
  else {
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar7 = FUN_18057a310();
      puStack_88 = (undefined8 *)CONCAT44(puStack_88._4_4_,0x881);
      iStack_80 = iVar6;
      FUN_18057a4b0(uVar7,4,&UNK_1807cd0f0,&UNK_1807d1150);
    }
  }
  if (lStack_78 != 0) {
    ___V_YAXPEAX_Z(lStack_78);
  }
  FUN_180745b60(uStack_30 ^ (ulonglong)auStack_a8);
  return;
}

