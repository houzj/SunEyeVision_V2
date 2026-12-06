
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805b0410(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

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
  undefined1 auStack_c8 [32];
  undefined8 *puStack_a8;
  int iStack_a0;
  longlong lStack_98;
  undefined8 uStack_90;
  undefined8 uStack_88;
  undefined *puStack_80;
  ulonglong auStack_78 [4];
  int *piStack_58;
  ulonglong uStack_50;
  
  uStack_88 = 0xfffffffffffffffe;
  uStack_50 = _DAT_1808559e0 ^ (ulonglong)auStack_c8;
  lVar8 = 0;
  lStack_98 = 0;
  uStack_90 = 0;
  plVar9 = (longlong *)(param_1 + 0x30);
  if (0xf < *(ulonglong *)(param_1 + 0x48)) {
    plVar9 = (longlong *)*plVar9;
  }
  uVar7 = func_0x000180577f10(param_2);
  puStack_a8 = &uStack_90;
  iVar6 = FUN_1806b97c0(uVar7,plVar9,&UNK_1807ce840,&lStack_98);
  if (iVar6 == 0) {
    puStack_80 = &UNK_1807c5d10;
    auStack_78[0] = 0;
    auStack_78[2] = 0;
    auStack_78[3] = 0;
    piStack_58 = (int *)0x0;
    auStack_78[1] = 0;
    uVar10 = extraout_XMM0_Da;
    if ((uRam0000000180976944 & 1) == 0) {
      uRam0000000180976944 = uRam0000000180976944 | 1;
      puRam0000000180976948 = &UNK_1807ecd40;
      uRam0000000180976950 = 0;
      uRam0000000180976958 = 0;
      uVar10 = FUN_180745c88(FUN_18075fac0);
    }
    lVar4 = lStack_98;
    iVar6 = FUN_1806b3240(uVar10,lStack_98,uStack_90,&puStack_80);
    uVar10 = extraout_XMM0_Da_00;
    if (lVar4 != 0) {
      uVar10 = ___V_YAXPEAX_Z(lVar4);
      lStack_98 = 0;
    }
    if (iVar6 == 0) {
      if ((uRam0000000180976944 & 1) == 0) {
        uRam0000000180976944 = uRam0000000180976944 | 1;
        puRam0000000180976948 = &UNK_1807ecd40;
        uRam0000000180976950 = 0;
        uRam0000000180976958 = 0;
        uVar10 = FUN_180745c88(FUN_18075fac0);
      }
      iVar6 = FUN_1806b42c0(uVar10,&puStack_80,param_3,param_4);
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
            puStack_a8 = (undefined8 *)CONCAT44(puStack_a8._4_4_,0x4c4);
            FUN_18057a4b0(0x180879360,2,&UNK_1807cd128,&UNK_1807cf410);
          }
        }
        piVar2 = piStack_58;
        puStack_80 = &UNK_1807c5d10;
        if ((piStack_58 != (int *)0x0) && (auStack_78[2] == 0)) {
          iVar6 = *piStack_58;
          if (0 < (longlong)iVar6) {
            do {
              puVar3 = *(undefined8 **)(piVar2 + lVar8 * 2 + 2);
              if (puVar3 != (undefined8 *)0x0) {
                (**(code **)*puVar3)(puVar3,1);
              }
              lVar8 = lVar8 + 1;
            } while (lVar8 < iVar6);
          }
          ___V_YAXPEAX_Z(piStack_58);
        }
        piStack_58 = (int *)0x0;
        if ((((auStack_78[0] & 1) != 0) &&
            (plVar9 = (longlong *)(auStack_78[0] & 0xfffffffffffffffe), plVar9[1] == 0)) &&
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
          puStack_a8 = (undefined8 *)CONCAT44(puStack_a8._4_4_,0x4c0);
          FUN_18057a4b0(uVar7,4,&UNK_1807cd150,&UNK_1807cf410);
        }
        puStack_80 = &UNK_1807c5d10;
        FUN_180578c10(auStack_78 + 2);
        FUN_1805714c0(auStack_78);
      }
    }
    else {
      cVar5 = FUN_18057a5b0(4);
      if (cVar5 != '\0') {
        uVar7 = FUN_18057a310();
        puStack_a8 = (undefined8 *)CONCAT44(puStack_a8._4_4_,0x4b9);
        FUN_18057a4b0(uVar7,4,&UNK_1807cd0c8,&UNK_1807cf410);
      }
      puStack_80 = &UNK_1807c5d10;
      FUN_180578c10(auStack_78 + 2);
      FUN_1805714c0(auStack_78);
    }
  }
  else {
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar7 = FUN_18057a310();
      puStack_a8 = (undefined8 *)CONCAT44(puStack_a8._4_4_,0x4b0);
      iStack_a0 = iVar6;
      FUN_18057a4b0(uVar7,4,&UNK_1807cd0f0,&UNK_1807cf410);
    }
  }
  if (lStack_98 != 0) {
    ___V_YAXPEAX_Z(lStack_98);
  }
  FUN_180745b60(uStack_50 ^ (ulonglong)auStack_c8);
  return;
}

