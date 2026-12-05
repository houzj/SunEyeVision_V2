
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180697dc0(longlong param_1,undefined4 *param_2)

{
  int *piVar1;
  undefined8 *puVar2;
  longlong *plVar3;
  longlong lVar4;
  char cVar5;
  int iVar6;
  undefined8 uVar7;
  undefined8 *puVar8;
  longlong *plVar9;
  longlong *plVar10;
  undefined8 *puVar11;
  undefined8 *puVar12;
  longlong *plVar13;
  undefined1 auStack_158 [32];
  longlong lStack_138;
  longlong lStack_130;
  longlong lStack_128;
  undefined4 uStack_120;
  int aiStack_118 [2];
  longlong *plStack_110;
  longlong *plStack_108;
  longlong *plStack_100;
  longlong *plStack_f8;
  longlong *plStack_f0;
  longlong lStack_e8;
  undefined1 *puStack_e0;
  longlong lStack_d8;
  longlong lStack_d0;
  longlong *plStack_c8;
  int *piStack_c0;
  undefined8 *apuStack_b8 [2];
  longlong *plStack_a8;
  undefined8 uStack_a0;
  longlong lStack_98;
  undefined1 uStack_88;
  undefined8 uStack_87;
  undefined8 uStack_7f;
  undefined8 uStack_77;
  undefined8 uStack_6f;
  undefined8 uStack_67;
  undefined8 uStack_5f;
  undefined8 uStack_57;
  undefined4 uStack_4f;
  undefined2 uStack_4b;
  undefined1 uStack_49;
  ulonglong uStack_48;
  
  uStack_a0 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_158;
  plStack_f0 = (longlong *)0x0;
  lStack_e8 = 0;
  puStack_e0 = (undefined1 *)0x0;
  lStack_d8 = 0;
  uStack_88 = 0;
  uStack_87 = 0;
  uStack_7f = 0;
  uStack_77 = 0;
  uStack_6f = 0;
  uStack_67 = 0;
  uStack_5f = 0;
  uStack_57 = 0;
  uStack_4f = 0;
  uStack_4b = 0;
  uStack_49 = 0;
  plStack_100 = (longlong *)0x0;
  plStack_f8 = (longlong *)0x0;
  aiStack_118[0] = 0;
  lStack_d0 = param_1 + 8;
  lStack_98 = lStack_d0;
  if (lStack_d0 != 0) {
    EnterCriticalSection(lStack_d0);
  }
  aiStack_118[0] = param_2[5];
  plVar10 = (longlong *)(param_2 + 6);
  if (0xf < *(ulonglong *)(param_2 + 0xc)) {
    plVar10 = (longlong *)*plVar10;
  }
  plVar13 = (longlong *)(param_2 + 0xe);
  plStack_f0 = plVar13;
  if (0xf < *(ulonglong *)(param_2 + 0x14)) {
    plStack_f0 = (longlong *)*plVar13;
  }
  lStack_e8 = (longlong)plVar10;
  _snprintf(&uStack_88,0x3f,&UNK_1807c90b0,*param_2);
  puStack_e0 = &uStack_88;
  lStack_d8 = (longlong)(param_2 + 0x26);
  if (0xf < *(ulonglong *)(param_2 + 0x2c)) {
    lStack_d8 = *(longlong *)lStack_d8;
  }
  plStack_c8 = (longlong *)FUN_1806979e0(param_1,*param_2,aiStack_118[0]);
  if (plStack_c8 == (longlong *)0x0) {
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar7 = FUN_18057a310();
      lStack_128 = CONCAT44(lStack_128._4_4_,aiStack_118[0]);
      lStack_138 = CONCAT44(lStack_138._4_4_,0xf0);
      lStack_130 = (longlong)plVar10;
      FUN_18057a4b0(uVar7,4,&UNK_1807e9a10,&UNK_1807e9a50);
    }
  }
  else {
    plStack_110 = (longlong *)0x0;
    plStack_108 = (longlong *)0x0;
    FUN_1805fbe80(&plStack_110,plStack_c8);
    plVar9 = plStack_108;
    plVar10 = plStack_110;
    plStack_f8 = plStack_108;
    plStack_100 = plStack_110;
    puVar2 = *(undefined8 **)(param_1 + 0x30);
    cVar5 = *(char *)((longlong)puVar2[1] + 0x19);
    puVar12 = puVar2;
    puVar11 = (undefined8 *)puVar2[1];
    while (cVar5 == '\0') {
      if (*(int *)(puVar11 + 4) < aiStack_118[0]) {
        puVar8 = (undefined8 *)puVar11[2];
        puVar11 = puVar12;
      }
      else {
        puVar8 = (undefined8 *)*puVar11;
      }
      puVar12 = puVar11;
      puVar11 = puVar8;
      cVar5 = *(char *)((longlong)puVar8 + 0x19);
    }
    if ((puVar12 == puVar2) || (aiStack_118[0] < *(int *)(puVar12 + 4))) {
      piStack_c0 = aiStack_118;
      lStack_138 = FUN_1805a2dc0(param_1 + 0x30,aiStack_118[0],&piStack_c0);
      FUN_1805a2e00(param_1 + 0x30,apuStack_b8,puVar12,lStack_138 + 0x20);
      puVar12 = apuStack_b8[0];
    }
    if (plVar9 != (longlong *)0x0) {
      LOCK();
      *(int *)(plVar9 + 1) = (int)plVar9[1] + 1;
      UNLOCK();
      plVar9 = plStack_108;
      plVar10 = plStack_110;
    }
    plVar3 = (longlong *)puVar12[6];
    puVar12[6] = plVar9;
    puVar12[5] = plVar10;
    plStack_a8 = plVar3;
    if (plVar3 != (longlong *)0x0) {
      LOCK();
      plVar9 = plVar3 + 1;
      *(int *)plVar9 = (int)*plVar9 + -1;
      UNLOCK();
      plVar10 = plStack_110;
      if ((int)*plVar9 == 0) {
        (**(code **)*plVar3)(plVar3);
        LOCK();
        piVar1 = (int *)((longlong)plVar3 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        plVar10 = plStack_110;
        if (*piVar1 == 0) {
          (**(code **)(*plStack_a8 + 8))();
          plVar10 = plStack_110;
        }
      }
    }
    iVar6 = (**(code **)(*plVar10 + 0x40))(plVar10,aiStack_118[0],0);
    if (iVar6 == 0) {
      FUN_180652e70(plVar10,&plStack_f0,aiStack_118[0]);
      plVar10 = plStack_c8;
      plVar9 = plVar13;
      if (0xf < *(ulonglong *)(param_2 + 0x14)) {
        plVar9 = (longlong *)*plVar13;
      }
      (**(code **)(*plStack_c8 + 0xf8))(plStack_c8,plVar9,param_2[0x12]);
      iVar6 = (**(code **)(*plVar10 + 0xe8))(plVar10,param_2[2]);
      if (iVar6 == 0) {
        (**(code **)(*plVar10 + 0x108))(plVar10,param_2[3],param_2[4]);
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
        plVar10 = plRam0000000180879370;
        lVar4 = lRam0000000180879368;
        if (plRam0000000180879370 != (longlong *)0x0) {
          LOCK();
          *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
          UNLOCK();
        }
        if (lVar4 == 0) {
          if (plVar10 != (longlong *)0x0) {
            LOCK();
            plVar13 = plVar10 + 1;
            *(int *)plVar13 = (int)*plVar13 + -1;
            UNLOCK();
            if ((int)*plVar13 == 0) {
              (**(code **)*plVar10)(plVar10);
              LOCK();
              piVar1 = (int *)((longlong)plVar10 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plVar10 + 8))(plVar10);
              }
            }
          }
        }
        else {
          iVar6 = *(int *)(lVar4 + 0x40);
          if (plVar10 != (longlong *)0x0) {
            LOCK();
            plVar9 = plVar10 + 1;
            *(int *)plVar9 = (int)*plVar9 + -1;
            UNLOCK();
            if ((int)*plVar9 == 0) {
              (**(code **)*plVar10)(plVar10);
              LOCK();
              piVar1 = (int *)((longlong)plVar10 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plVar10 + 8))(plVar10);
              }
            }
          }
          if (iVar6 < 2) {
            if (0xf < *(ulonglong *)(param_2 + 0x14)) {
              plVar13 = (longlong *)*plVar13;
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
            uStack_120 = param_2[2];
            lStack_130 = CONCAT44(lStack_130._4_4_,aiStack_118[0]);
            lStack_138 = CONCAT44(lStack_138._4_4_,0x10c);
            lStack_128 = (longlong)plVar13;
            FUN_18057a4b0(0x180879360,1,&UNK_1807e9c58,&UNK_1807e9a50);
          }
        }
      }
      else {
        cVar5 = FUN_18057a5b0(4);
        if (cVar5 != '\0') {
          uVar7 = FUN_18057a310();
          lStack_138 = CONCAT44(lStack_138._4_4_,0x106);
          FUN_18057a4b0(uVar7,4,&UNK_1807e9bc8,&UNK_1807e9a50);
        }
      }
    }
    else {
      cVar5 = FUN_18057a5b0(4);
      if (cVar5 != '\0') {
        uVar7 = FUN_18057a310();
        lStack_138 = CONCAT44(lStack_138._4_4_,0xfc);
        FUN_18057a4b0(uVar7,4,&UNK_1807e9c08,&UNK_1807e9a50);
      }
    }
  }
  if (lStack_d0 != 0) {
    LeaveCriticalSection();
  }
  plVar10 = plStack_f8;
  if (plStack_f8 != (longlong *)0x0) {
    LOCK();
    plVar13 = plStack_f8 + 1;
    *(int *)plVar13 = (int)*plVar13 + -1;
    UNLOCK();
    if ((int)*plVar13 == 0) {
      (**(code **)*plStack_f8)(plStack_f8);
      LOCK();
      piVar1 = (int *)((longlong)plVar10 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*plStack_f8 + 8))();
      }
    }
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_158);
  return;
}

