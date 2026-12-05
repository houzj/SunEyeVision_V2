
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180654920(longlong param_1,longlong *param_2)

{
  int *piVar1;
  longlong *plVar2;
  int iVar3;
  bool bVar4;
  longlong *plVar5;
  char cVar6;
  undefined8 uVar7;
  longlong lVar8;
  undefined1 *puVar9;
  longlong lVar10;
  longlong *plVar11;
  longlong *plVar12;
  undefined1 auStack_c8 [32];
  undefined4 uStack_a8;
  longlong *plStack_a0;
  longlong lStack_98;
  undefined8 uStack_90;
  undefined1 uStack_88;
  undefined7 uStack_87;
  undefined8 uStack_78;
  ulonglong uStack_70;
  undefined8 auStack_68 [3];
  ulonglong uStack_50;
  ulonglong uStack_48;
  
  uStack_90 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_c8;
  cVar6 = FUN_18057a5b0(2);
  if (cVar6 != '\0') {
    plVar12 = param_2;
    if (0xf < (ulonglong)param_2[3]) {
      plVar12 = (longlong *)*param_2;
    }
    uVar7 = FUN_18057a310();
    uStack_a8 = 0x163;
    plStack_a0 = plVar12;
    FUN_18057a4b0(uVar7,2,&UNK_1807e5e30,&UNK_1807e5e00);
  }
  uStack_70 = 0xf;
  uStack_78 = 0;
  uStack_88 = 0;
  FUN_180577f30(&uStack_88,param_2,0,0xffffffffffffffff);
  lVar8 = FUN_1805820d0(&uStack_88,&UNK_1807cd240,0,3);
  if (lVar8 != -1) {
    uVar7 = FUN_1805820d0(&uStack_88,&UNK_1807cd240,lVar8 + 1,3);
    puVar9 = (undefined1 *)FUN_1805815f0(&uStack_88,auStack_68,0,uVar7);
    if (&uStack_88 != puVar9) {
      if (0xf < uStack_70) {
        __3_YAXPEAX_Z(CONCAT71(uStack_87,uStack_88));
      }
      uStack_70 = 0xf;
      uStack_78 = 0;
      uStack_88 = 0;
      FUN_180581c90(&uStack_88,puVar9);
    }
    if (0xf < uStack_50) {
      __3_YAXPEAX_Z(auStack_68[0]);
    }
    FUN_180581e20(&uStack_88,&UNK_1807cd240,3);
  }
  bVar4 = false;
  lVar8 = param_1 + 0x178;
  lStack_98 = lVar8;
  if (lVar8 != 0) {
    EnterCriticalSection(lVar8);
  }
  plVar12 = (longlong *)**(longlong **)(param_1 + 0x168);
  if (plVar12 != *(longlong **)(param_1 + 0x168)) {
    do {
      plVar11 = plVar12 + 2;
      puVar9 = &uStack_88;
      if (0xf < uStack_70) {
        puVar9 = (undefined1 *)CONCAT71(uStack_87,uStack_88);
      }
      lVar10 = FUN_1805820d0(plVar11,puVar9,0,uStack_78);
      if (lVar10 == 0) {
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
        lVar10 = lRam0000000180879368;
        if (plRam0000000180879370 != (longlong *)0x0) {
          LOCK();
          *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
          UNLOCK();
        }
        if (lVar10 == 0) {
          if (plVar5 != (longlong *)0x0) {
            LOCK();
            plVar11 = plVar5 + 1;
            *(int *)plVar11 = (int)*plVar11 + -1;
            UNLOCK();
            if ((int)*plVar11 == 0) {
              (**(code **)*plVar5)(plVar5);
              LOCK();
              piVar1 = (int *)((longlong)plVar5 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plVar5 + 8))(plVar5);
              }
            }
          }
        }
        else {
          iVar3 = *(int *)(lVar10 + 0x40);
          if (plVar5 != (longlong *)0x0) {
            LOCK();
            plVar2 = plVar5 + 1;
            *(int *)plVar2 = (int)*plVar2 + -1;
            UNLOCK();
            if ((int)*plVar2 == 0) {
              (**(code **)*plVar5)(plVar5);
              LOCK();
              piVar1 = (int *)((longlong)plVar5 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plVar5 + 8))(plVar5);
              }
            }
          }
          if (iVar3 < 3) {
            if (0xf < (ulonglong)plVar12[5]) {
              plVar11 = (longlong *)*plVar11;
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
            uStack_a8 = 0x175;
            plStack_a0 = plVar11;
            FUN_18057a4b0(0x180879360,2,&UNK_1807e5e58,&UNK_1807e5e00);
          }
        }
        plVar11 = (longlong *)*plVar12;
        *(longlong *)plVar12[1] = *plVar12;
        *(longlong *)(*plVar12 + 8) = plVar12[1];
        *(longlong *)(param_1 + 0x170) = *(longlong *)(param_1 + 0x170) + -1;
        if (0xf < (ulonglong)plVar12[5]) {
          __3_YAXPEAX_Z(plVar12[2]);
        }
        plVar12[5] = 0xf;
        plVar12[4] = 0;
        *(undefined1 *)(plVar12 + 2) = 0;
        __3_YAXPEAX_Z(plVar12);
        bVar4 = true;
      }
      else {
        plVar11 = (longlong *)*plVar12;
      }
      plVar12 = plVar11;
    } while (plVar11 != *(longlong **)(param_1 + 0x168));
    if (bVar4) goto code_r0x000180654cd7;
  }
  cVar6 = FUN_18057a5b0(3);
  if (cVar6 != '\0') {
    uVar7 = FUN_18057a310();
    uStack_a8 = 0x181;
    FUN_18057a4b0(uVar7,3,&UNK_1807e6010,&UNK_1807e5e00);
  }
code_r0x000180654cd7:
  if (lVar8 != 0) {
    LeaveCriticalSection(lVar8);
  }
  if (0xf < uStack_70) {
    __3_YAXPEAX_Z(CONCAT71(uStack_87,uStack_88));
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_c8);
  return;
}

