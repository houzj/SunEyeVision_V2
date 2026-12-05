
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180591370(void)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  longlong *plVar4;
  char cVar5;
  int iVar6;
  undefined8 uVar7;
  undefined8 ***pppuVar8;
  undefined1 **ppuVar9;
  int iVar10;
  undefined4 extraout_XMM0_Da;
  undefined1 auStack_118 [32];
  undefined4 uStack_f8;
  int iStack_f0;
  undefined *puStack_e8;
  undefined8 *puStack_e0;
  undefined8 uStack_d8;
  undefined1 *puStack_d0;
  undefined1 auStack_c8 [16];
  undefined8 uStack_b8;
  undefined8 uStack_b0;
  undefined1 auStack_a8 [16];
  undefined8 uStack_98;
  undefined8 uStack_90;
  undefined8 uStack_88;
  undefined1 *puStack_80;
  undefined8 **appuStack_78 [2];
  undefined8 *puStack_68;
  undefined8 *puStack_60;
  undefined8 auStack_58 [3];
  ulonglong uStack_40;
  ulonglong uStack_38;
  int iVar11;
  
  uStack_88 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_118;
  iVar11 = 0x100;
  iVar10 = 0x100;
  puStack_e8 = &UNK_1807ebe48;
  puStack_e0 = (undefined8 *)0x0;
  uStack_d8 = 0;
  puStack_e0 = (undefined8 *)FUN_1806a5a40();
  iVar6 = FUN_180590d00(extraout_XMM0_Da,&puStack_e8);
  if (iVar6 == 0) {
    puStack_60 = (undefined8 **)0xf;
    puStack_68 = (undefined8 **)0x0;
    appuStack_78[0] = (undefined8 **)((ulonglong)appuStack_78[0] & 0xffffffffffffff00);
    FUN_180577de0(appuStack_78,&UNK_1807c90ad,0);
    puStack_d0 = auStack_c8;
    uStack_b0 = 0xf;
    uStack_b8 = 0;
    auStack_c8[0] = 0;
    FUN_180577f30(auStack_c8,appuStack_78,0,0xffffffffffffffff);
    uStack_90 = 0xf;
    uStack_98 = 0;
    auStack_a8[0] = 0;
    FUN_180577de0(auStack_a8,&UNK_1807cb5c8,0x14);
    pppuVar8 = (undefined8 ***)FUN_1806a6c10(&puStack_e8,auStack_58,auStack_a8,auStack_c8);
    if (appuStack_78 != pppuVar8) {
      if ((undefined8 **)0xf < puStack_60) {
        __3_YAXPEAX_Z(appuStack_78[0]);
      }
      puStack_60 = (undefined8 *)0xf;
      puStack_68 = (undefined8 *)0x0;
      appuStack_78[0] = (undefined8 **)((ulonglong)appuStack_78[0] & 0xffffffffffffff00);
      if (pppuVar8[3] < (undefined8 **)0x10) {
        if (pppuVar8[2] != (undefined8 **)0xffffffffffffffff) {
          memmove(appuStack_78,pppuVar8);
        }
      }
      else {
        appuStack_78[0] = *pppuVar8;
        *pppuVar8 = (undefined8 **)0x0;
      }
      puStack_68 = pppuVar8[2];
      puStack_60 = pppuVar8[3];
      pppuVar8[3] = (undefined8 **)0xf;
      pppuVar8[2] = (undefined8 **)0x0;
      *(undefined1 *)pppuVar8 = 0;
    }
    if (0xf < uStack_40) {
      __3_YAXPEAX_Z(auStack_58[0]);
    }
    pppuVar8 = appuStack_78;
    if ((undefined8 **)0xf < puStack_60) {
      pppuVar8 = (undefined8 ***)appuStack_78[0];
    }
    iVar6 = atoi(pppuVar8);
    if (iVar6 < 0x100) {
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
      iVar10 = iVar11;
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
        iVar11 = *(int *)(lVar3 + 0x40);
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
        if (iVar11 < 5) {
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
          uStack_f8 = 0x8a;
          iStack_f0 = iVar6;
          FUN_18057a4b0(0x180879360,4,&UNK_1807cb660,&UNK_1807cb618);
        }
      }
    }
    else {
      iVar10 = iVar6;
      if (9000 < iVar6) {
        iVar10 = 9000;
      }
    }
    if ((undefined8 **)0xf < puStack_60) {
      __3_YAXPEAX_Z(appuStack_78[0]);
    }
    puStack_60 = (undefined8 *)0xf;
    puStack_68 = (undefined8 *)0x0;
    appuStack_78[0] = (undefined8 **)((ulonglong)appuStack_78[0] & 0xffffffffffffff00);
    ppuVar9 = &puStack_80;
  }
  else {
    cVar5 = FUN_18057a5b0(3);
    if (cVar5 != '\0') {
      uVar7 = FUN_18057a310();
      uStack_f8 = 0x81;
      FUN_18057a4b0(uVar7,3,&UNK_1807cb5e0,&UNK_1807cb618);
    }
    ppuVar9 = &puStack_d0;
  }
  puStack_e8 = &UNK_1807ebe48;
  FUN_1806a52f0(&puStack_e0,ppuVar9,*puStack_e0,puStack_e0);
  __3_YAXPEAX_Z(puStack_e0);
  cVar5 = FUN_18057a5b0(2);
  if (cVar5 != '\0') {
    uVar7 = FUN_18057a310();
    uStack_f8 = 0x94;
    iStack_f0 = iVar10;
    FUN_18057a4b0(uVar7,2,&UNK_1807cb640,&UNK_1807cb618);
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_118);
  return;
}

