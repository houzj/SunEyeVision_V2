
/* WARNING: Type propagation algorithm not settling */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805922b0(undefined4 param_1)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  longlong *plVar4;
  char cVar5;
  int iVar6;
  undefined8 *puVar7;
  undefined8 uVar8;
  undefined8 *******pppppppuVar9;
  undefined1 auStack_138 [32];
  undefined4 uStack_118;
  undefined8 *puStack_110;
  undefined8 uStack_108;
  undefined8 *******apppppppuStack_100 [2];
  undefined8 ******ppppppuStack_f0;
  undefined8 ******ppppppuStack_e8;
  undefined8 *******apppppppuStack_e0 [3];
  ulonglong uStack_c8;
  undefined2 uStack_c0;
  undefined6 uStack_be;
  undefined8 uStack_b0;
  ulonglong uStack_a8;
  undefined8 auStack_a0 [3];
  ulonglong uStack_88;
  undefined8 auStack_80 [3];
  ulonglong uStack_68;
  undefined8 *******apppppppuStack_60 [3];
  ulonglong uStack_48;
  undefined8 auStack_40 [3];
  ulonglong uStack_28;
  ulonglong uStack_20;
  
  uStack_108 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_138;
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
    param_1 = FUN_180745c88(&UNK_18075e4e0);
  }
  plVar4 = plRam0000000180879370;
  lVar3 = lRam0000000180879368;
  if (plRam0000000180879370 != (longlong *)0x0) {
    LOCK();
    *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
    UNLOCK();
  }
  if (lVar3 == 0) {
    if (plVar4 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar4 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        param_1 = (**(code **)*plVar4)(plVar4);
        LOCK();
        piVar2 = (int *)((longlong)plVar4 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          param_1 = (**(code **)(*plVar4 + 8))(plVar4);
        }
      }
    }
  }
  else {
    iVar6 = *(int *)(lVar3 + 0x40);
    if (plVar4 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar4 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        param_1 = (**(code **)*plVar4)(plVar4);
        LOCK();
        piVar2 = (int *)((longlong)plVar4 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          param_1 = (**(code **)(*plVar4 + 8))(plVar4);
        }
      }
    }
    if (iVar6 < 2) {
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
      uStack_118 = 0x13a;
      param_1 = FUN_18057a4b0(0x180879360,1,&UNK_1807cb960,&UNK_1807cb980);
    }
  }
  ppppppuStack_e8 = (undefined8 ******)0x7;
  ppppppuStack_f0 = (undefined8 ******)0x0;
  apppppppuStack_100[0] =
       (undefined8 *******)((ulonglong)apppppppuStack_100[0] & 0xffffffffffff0000);
  iVar6 = FUN_1805921b0(param_1,apppppppuStack_100);
  if (iVar6 == 0) {
    pppppppuVar9 = apppppppuStack_100;
    if ((undefined8 ******)0x7 < ppppppuStack_e8) {
      pppppppuVar9 = apppppppuStack_100[0];
    }
    FUN_18058d1f0(apppppppuStack_e0,pppppppuVar9);
    pppppppuVar9 = apppppppuStack_e0;
    if (7 < uStack_c8) {
      pppppppuVar9 = apppppppuStack_e0[0];
    }
    iVar6 = _waccess(pppppppuVar9,0);
    if (iVar6 == -1) {
      if (7 < uStack_c8) {
code_r0x0001805925af:
        __3_YAXPEAX_Z(apppppppuStack_e0[0]);
      }
    }
    else {
      if (7 < uStack_c8) {
        __3_YAXPEAX_Z(apppppppuStack_e0[0]);
      }
      pppppppuVar9 = apppppppuStack_100;
      if ((undefined8 ******)0x7 < ppppppuStack_e8) {
        pppppppuVar9 = apppppppuStack_100[0];
      }
      cVar5 = FUN_18058ded0(pppppppuVar9);
      if ((cVar5 == '\0') && (cVar5 = FUN_18057a5b0(3), cVar5 != '\0')) {
        pppppppuVar9 = apppppppuStack_100;
        if ((undefined8 ******)0x7 < ppppppuStack_e8) {
          pppppppuVar9 = apppppppuStack_100[0];
        }
        puStack_110 = (undefined8 *)FUN_1806ab720(apppppppuStack_60,pppppppuVar9);
        if (0xf < (ulonglong)puStack_110[3]) {
          puStack_110 = (undefined8 *)*puStack_110;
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
        uStack_118 = 0x148;
        FUN_18057a4b0(0x180879360,3,&UNK_1807cb740,&UNK_1807cb980);
        apppppppuStack_e0[0] = apppppppuStack_60[0];
        if (0xf < uStack_48) goto code_r0x0001805925af;
      }
    }
    pppppppuVar9 = apppppppuStack_100;
    if ((undefined8 ******)0x7 < ppppppuStack_e8) {
      pppppppuVar9 = apppppppuStack_100[0];
    }
    cVar5 = FUN_18058e0f0(pppppppuVar9);
    if (cVar5 == '\0') {
      cVar5 = FUN_18057a5b0(4);
      if (cVar5 != '\0') {
        pppppppuVar9 = apppppppuStack_100;
        if ((undefined8 ******)0x7 < ppppppuStack_e8) {
          pppppppuVar9 = apppppppuStack_100[0];
        }
        puVar7 = (undefined8 *)FUN_1806ab720(auStack_a0,pppppppuVar9);
        if (0xf < (ulonglong)puVar7[3]) {
          puVar7 = (undefined8 *)*puVar7;
        }
        uVar8 = FUN_18057a310();
        uStack_118 = 0x151;
        puStack_110 = puVar7;
        FUN_18057a4b0(uVar8,4,&UNK_1807cb770,&UNK_1807cb980);
        auStack_40[0] = auStack_a0[0];
        uStack_28 = uStack_88;
joined_r0x0001805927ce:
        if (0xf < uStack_28) {
          __3_YAXPEAX_Z(auStack_40[0]);
        }
      }
    }
    else {
      uVar8 = FUN_180583420(auStack_80,apppppppuStack_100,&UNK_1807c92bc);
      pppppppuVar9 = (undefined8 *******)FUN_180583510(&uStack_c0,uVar8,&UNK_1807cb7a0);
      if (apppppppuStack_100 != (undefined8 ********)pppppppuVar9) {
        if ((undefined8 ******)0x7 < ppppppuStack_e8) {
          __3_YAXPEAX_Z(apppppppuStack_100[0]);
        }
        ppppppuStack_e8 = (undefined8 ******)0x7;
        ppppppuStack_f0 = (undefined8 ******)0x0;
        apppppppuStack_100[0] =
             (undefined8 *******)((ulonglong)apppppppuStack_100[0] & 0xffffffffffff0000);
        if (pppppppuVar9[3] < (undefined8 ******)0x8) {
          if ((longlong)pppppppuVar9[2] + 1 != 0) {
            memmove(apppppppuStack_100,pppppppuVar9,((longlong)pppppppuVar9[2] + 1) * 2);
          }
        }
        else {
          apppppppuStack_100[0] = (undefined8 *******)*pppppppuVar9;
          *pppppppuVar9 = (undefined8 ******)0x0;
        }
        ppppppuStack_f0 = pppppppuVar9[2];
        ppppppuStack_e8 = pppppppuVar9[3];
        pppppppuVar9[3] = (undefined8 ******)0x7;
        pppppppuVar9[2] = (undefined8 ******)0x0;
        *(undefined2 *)pppppppuVar9 = 0;
      }
      if (7 < uStack_a8) {
        __3_YAXPEAX_Z(CONCAT62(uStack_be,uStack_c0));
      }
      uStack_a8 = 7;
      uStack_b0 = 0;
      uStack_c0 = 0;
      if (7 < uStack_68) {
        __3_YAXPEAX_Z(auStack_80[0]);
      }
      pppppppuVar9 = apppppppuStack_100;
      if ((undefined8 ******)0x7 < ppppppuStack_e8) {
        pppppppuVar9 = apppppppuStack_100[0];
      }
      cVar5 = FUN_18058e0f0(pppppppuVar9);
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
        plVar4 = plRam0000000180879370;
        lVar3 = lRam0000000180879368;
        if (plRam0000000180879370 != (longlong *)0x0) {
          LOCK();
          *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
          UNLOCK();
        }
        if (lVar3 == 0) {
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
        }
        else {
          iVar6 = *(int *)(lVar3 + 0x40);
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
          if (iVar6 < 2) {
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
            uStack_118 = 0x15f;
            FUN_18057a4b0(0x180879360,1,&UNK_1807cb9e8,&UNK_1807cb980);
          }
        }
        goto joined_r0x000180592933;
      }
      cVar5 = FUN_18057a5b0(4);
      if (cVar5 != '\0') {
        pppppppuVar9 = apppppppuStack_100;
        if ((undefined8 ******)0x7 < ppppppuStack_e8) {
          pppppppuVar9 = apppppppuStack_100[0];
        }
        puVar7 = (undefined8 *)FUN_1806ab720(auStack_40,pppppppuVar9);
        if (0xf < (ulonglong)puVar7[3]) {
          puVar7 = (undefined8 *)*puVar7;
        }
        uVar8 = FUN_18057a310();
        uStack_118 = 0x15b;
        puStack_110 = puVar7;
        FUN_18057a4b0(uVar8,4,&UNK_1807cb770,&UNK_1807cb980);
        goto joined_r0x0001805927ce;
      }
    }
    if ((undefined8 ******)0x7 < ppppppuStack_e8) {
      __3_YAXPEAX_Z(apppppppuStack_100[0]);
    }
  }
  else {
joined_r0x000180592933:
    if ((undefined8 ******)0x7 < ppppppuStack_e8) {
      __3_YAXPEAX_Z(apppppppuStack_100[0]);
    }
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_138);
  return;
}

