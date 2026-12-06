
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805b6ce0(longlong param_1,undefined8 *param_2,undefined4 param_3)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  longlong *plVar4;
  char cVar5;
  undefined4 uVar6;
  int iVar7;
  undefined8 uVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  ulonglong uVar11;
  undefined1 *puVar12;
  undefined8 *puVar13;
  undefined8 *puVar14;
  undefined1 auStack_e8 [32];
  undefined4 uStack_c8;
  undefined8 *puStack_c0;
  undefined1 *puStack_b8;
  undefined8 *puStack_b0;
  uint uStack_a8;
  undefined8 *puStack_98;
  undefined8 *puStack_90;
  undefined8 uStack_88;
  int iStack_80;
  ulonglong *puStack_78;
  undefined8 uStack_70;
  undefined1 uStack_68;
  undefined7 uStack_67;
  undefined8 uStack_58;
  ulonglong uStack_50;
  ulonglong uStack_48;
  
  uStack_70 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_e8;
  cVar5 = FUN_18057a5b0(1);
  if (cVar5 != '\0') {
    uVar8 = FUN_18057a310();
    uStack_c8 = 0x2a0;
    puStack_c0 = param_2;
    FUN_18057a4b0(uVar8,1,&UNK_1807cfea0,&UNK_1807cfe68);
  }
  if (param_2 != (undefined8 *)0x0) {
    puStack_98 = (undefined8 *)0x0;
    puStack_90 = (undefined8 *)0x0;
    uStack_88 = 0;
    iStack_80 = FUN_18058ce70(param_2,param_3,&UNK_1807cc60c,&puStack_98);
    puVar14 = puStack_90;
    puVar13 = puStack_98;
    if ((iStack_80 == 0) && (uVar11 = (longlong)puStack_90 - (longlong)puStack_98 >> 5, 2 < uVar11))
    {
      uStack_50 = 0xf;
      uStack_58 = 0;
      uStack_68 = 0;
      puVar10 = (undefined8 *)(param_1 + 0x10);
      FUN_180577f30(&uStack_68,puVar10,0,0xffffffffffffffff);
      FUN_1805b73a0(param_1);
      puStack_78 = puVar13 + 3;
      puVar9 = puVar13;
      if (0xf < *puStack_78) {
        puVar9 = (undefined8 *)*puVar13;
      }
      uVar6 = atoi(puVar9);
      *(undefined4 *)(param_1 + 0x78) = uVar6;
      puVar9 = puVar13 + 4;
      if (puVar10 != puVar9) {
        FUN_180577f30(puVar10,puVar9,0,0xffffffffffffffff);
      }
      if ((undefined8 *)(param_1 + 0x30) != puVar13 + 8) {
        FUN_180577f30((undefined8 *)(param_1 + 0x30),puVar13 + 8,0,0xffffffffffffffff);
      }
      puVar10 = (undefined8 *)(param_1 + 0xf0);
      if (uVar11 < 4) {
        FUN_180577de0(puVar10,&UNK_1807c90ad,0);
      }
      else if (puVar10 != puVar13 + 0xc) {
        FUN_180577f30(puVar10,puVar13 + 0xc,0,0xffffffffffffffff);
      }
      *(undefined1 *)(param_1 + 0x289) = 1;
      if (4 < uVar11) {
        puVar10 = puVar13 + 0x10;
        if (0xf < (ulonglong)puVar13[0x13]) {
          puVar10 = (undefined8 *)*puVar10;
        }
        iVar7 = atoi(puVar10);
        *(bool *)(param_1 + 0x289) = iVar7 != 0;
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
      plVar4 = plRam0000000180879370;
      lVar3 = lRam0000000180879368;
      puVar10 = puVar13;
      if (plRam0000000180879370 != (longlong *)0x0) {
        LOCK();
        *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
        UNLOCK();
        puVar14 = puStack_90;
        puVar10 = puStack_98;
      }
      if (lVar3 == 0) {
        if (plVar4 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar4 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          puVar14 = puStack_90;
          puVar10 = puStack_98;
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar4)(plVar4);
            LOCK();
            piVar2 = (int *)((longlong)plVar4 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            puVar14 = puStack_90;
            puVar10 = puStack_98;
            if (*piVar2 == 0) {
              (**(code **)(*plVar4 + 8))(plVar4);
              puVar14 = puStack_90;
              puVar10 = puStack_98;
            }
          }
        }
      }
      else {
        iVar7 = *(int *)(lVar3 + 0x40);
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
        puVar10 = puStack_98;
        puVar14 = puStack_90;
        if (iVar7 < 3) {
          if (0xf < (ulonglong)puVar13[7]) {
            puVar9 = (undefined8 *)*puVar9;
          }
          puVar12 = &uStack_68;
          if (0xf < uStack_50) {
            puVar12 = (undefined1 *)CONCAT71(uStack_67,uStack_68);
          }
          puVar13 = puStack_98;
          if (0xf < *puStack_78) {
            puVar13 = (undefined8 *)*puStack_98;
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
          uStack_a8 = (uint)*(byte *)(param_1 + 0x289);
          uStack_c8 = 0x2d8;
          puStack_c0 = puVar13;
          puStack_b8 = puVar12;
          puStack_b0 = puVar9;
          FUN_18057a4b0(0x180879360,2,&UNK_1807cfdb0,&UNK_1807cfe68);
          puVar14 = puStack_90;
        }
      }
      *(undefined8 *)(param_1 + 0x174) = 0;
      *(undefined1 *)(param_1 + 0x7d) = 1;
      *(undefined1 *)(param_1 + 0xed) = 0;
      if ((uRam0000000180879578 & 1) == 0) {
        uRam0000000180879578 = uRam0000000180879578 | 1;
        FUN_1805a6e80();
        FUN_180745c88(&UNK_18075e9f0);
      }
      if (lRam0000000180879478 != 0) {
        SetEvent();
      }
      if (0xf < uStack_50) {
        __3_YAXPEAX_Z(CONCAT71(uStack_67,uStack_68));
      }
      uStack_50 = 0xf;
      uStack_58 = 0;
      uStack_68 = 0;
      for (puVar13 = puVar10; puVar13 != puVar14; puVar13 = puVar13 + 4) {
        if (0xf < (ulonglong)puVar13[3]) {
          __3_YAXPEAX_Z(*puVar13);
        }
        puVar13[3] = 0xf;
        puVar13[2] = 0;
        *(undefined1 *)puVar13 = 0;
      }
      __3_YAXPEAX_Z(puVar10);
    }
    else {
      cVar5 = FUN_18057a5b0(4);
      if (cVar5 != '\0') {
        uVar8 = FUN_18057a310();
        puStack_b8 = (undefined1 *)CONCAT44(puStack_b8._4_4_,3);
        uStack_c8 = 0x2af;
        puStack_c0 = (undefined8 *)((longlong)puVar14 - (longlong)puVar13 >> 5);
        FUN_18057a4b0(uVar8,4,&UNK_1807cfd28,&UNK_1807cfe68);
      }
      puVar10 = puVar13;
      if (puVar13 != (undefined8 *)0x0) {
        for (; puVar10 != puVar14; puVar10 = puVar10 + 4) {
          if (0xf < (ulonglong)puVar10[3]) {
            __3_YAXPEAX_Z(*puVar10);
          }
          puVar10[3] = 0xf;
          puVar10[2] = 0;
          *(undefined1 *)puVar10 = 0;
        }
        __3_YAXPEAX_Z(puVar13);
      }
    }
    cVar5 = FUN_18057a5b0(2);
    if (cVar5 != '\0') {
      uVar8 = FUN_18057a310();
      uStack_c8 = 0x2e3;
      FUN_18057a4b0(uVar8,2,&UNK_1807cfe28,&UNK_1807cfe68);
    }
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_e8);
  return;
}

