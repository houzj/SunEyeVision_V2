
void FUN_1805d7bb0(longlong param_1,longlong *param_2)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  longlong lVar4;
  undefined8 *puVar5;
  char cVar6;
  undefined8 uVar7;
  longlong *plVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  undefined8 *puVar11;
  undefined8 *puVar12;
  undefined8 *puVar13;
  undefined4 uVar14;
  uint auStackX_8 [2];
  uint *puStackX_18;
  undefined8 *puStackX_20;
  longlong in_stack_ffffffffffffff88;
  undefined8 in_stack_ffffffffffffff90;
  undefined4 uVar15;
  undefined8 *puStack_60;
  undefined8 uStack_58;
  longlong *plStack_50;
  longlong lStack_48;
  longlong *plStack_40;
  longlong lStack_38;
  
  uStack_58 = 0;
  puStack_60 = (undefined8 *)FUN_18058c5d0(param_1,0,0);
  uVar14 = FUN_180699da0(param_1 + 0x7d490,&puStack_60);
  puVar13 = puStack_60;
  auStackX_8[0] = 0xffffffff;
  puVar12 = (undefined8 *)*puStack_60;
  do {
    uVar15 = (undefined4)((ulonglong)in_stack_ffffffffffffff88 >> 0x20);
    if (puVar12 == puVar13) {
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
      plVar8 = plRam0000000180879370;
      lVar4 = lRam0000000180879368;
      if (plRam0000000180879370 != (longlong *)0x0) {
        LOCK();
        *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
        UNLOCK();
        puVar13 = puStack_60;
      }
      if (lVar4 == 0) {
        if (plVar8 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar8 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          puVar13 = puStack_60;
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar8)(plVar8);
            LOCK();
            piVar2 = (int *)((longlong)plVar8 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            puVar13 = puStack_60;
            if (*piVar2 == 0) {
              (**(code **)(*plVar8 + 8))(plVar8);
              puVar13 = puStack_60;
            }
          }
        }
      }
      else {
        iVar3 = *(int *)(lVar4 + 0x40);
        if (plVar8 != (longlong *)0x0) {
          LOCK();
          plVar1 = plVar8 + 1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)*plVar1 == 0) {
            (**(code **)*plVar8)(plVar8);
            LOCK();
            piVar2 = (int *)((longlong)plVar8 + 0xc);
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (*piVar2 == 0) {
              (**(code **)(*plVar8 + 8))(plVar8);
            }
          }
        }
        puVar13 = puStack_60;
        if (iVar3 < 1) {
          lVar4 = param_2[1];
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
          FUN_18057a4b0(0x180879360,0,&UNK_1807d61a0,&UNK_1807d60d8,CONCAT44(uVar15,0x613),lVar4);
          puVar13 = puStack_60;
        }
      }
      puVar12 = (undefined8 *)*puVar13;
      *puVar13 = puVar13;
      puVar13[1] = puVar13;
      if (puVar12 != puVar13) {
        do {
          puVar5 = (undefined8 *)*puVar12;
          plVar8 = (longlong *)puVar12[3];
          if (plVar8 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar8 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            puVar13 = puStack_60;
            if ((int)*plVar1 == 0) {
              (**(code **)*plVar8)(plVar8);
              LOCK();
              piVar2 = (int *)((longlong)plVar8 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              puVar13 = puStack_60;
              if (*piVar2 == 0) {
                (**(code **)(*plVar8 + 8))(plVar8);
                puVar13 = puStack_60;
              }
            }
          }
          __3_YAXPEAX_Z(puVar12);
          puVar12 = puVar5;
        } while (puVar5 != puVar13);
      }
      __3_YAXPEAX_Z(puVar13);
      return;
    }
    plStack_50 = (longlong *)0x0;
    lStack_48 = 0;
    plStack_50 = (longlong *)FUN_1805a18b0(uVar14,0,0);
    plStack_40 = (longlong *)0x0;
    lStack_38 = 0;
    plStack_40 = (longlong *)FUN_1805a18b0();
    plVar8 = (longlong *)puVar12[2];
    if (plVar8 == (longlong *)0x0) {
      cVar6 = FUN_18057a5b0(4);
      uVar14 = (undefined4)((ulonglong)in_stack_ffffffffffffff88 >> 0x20);
      if (cVar6 != '\0') {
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
        in_stack_ffffffffffffff88 = CONCAT44(uVar14,0x60f);
        FUN_18057a4b0(0x180879360,4,&UNK_1807d61d0,&UNK_1807d60d8,in_stack_ffffffffffffff88);
      }
code_r0x0001805d7e7f:
      plVar8 = (longlong *)*plStack_40;
      *plStack_40 = (longlong)plStack_40;
      plStack_40[1] = (longlong)plStack_40;
      lStack_38 = 0;
      if (plVar8 != plStack_40) {
        do {
          plVar8 = (longlong *)*plVar8;
          __3_YAXPEAX_Z();
        } while (plVar8 != plStack_40);
      }
      __3_YAXPEAX_Z(plStack_40);
      plVar8 = (longlong *)*plStack_50;
      *plStack_50 = (longlong)plStack_50;
      plStack_50[1] = (longlong)plStack_50;
      lStack_48 = 0;
      if (plVar8 != plStack_50) {
        do {
          plVar8 = (longlong *)*plVar8;
          __3_YAXPEAX_Z();
        } while (plVar8 != plStack_50);
      }
    }
    else {
      (**(code **)(*plVar8 + 0xd8))(plVar8,&plStack_50);
      (**(code **)(*(longlong *)puVar12[2] + 0xe0))((longlong *)puVar12[2],&plStack_40);
      auStackX_8[0] = (**(code **)(*(longlong *)puVar12[2] + 0x58))();
      if (0x7fffffff < auStackX_8[0]) {
        cVar6 = FUN_18057a5b0(4);
        uVar14 = (undefined4)((ulonglong)in_stack_ffffffffffffff88 >> 0x20);
        uVar15 = (undefined4)((ulonglong)in_stack_ffffffffffffff90 >> 0x20);
        if (cVar6 != '\0') {
          uVar7 = FUN_18057a310();
          in_stack_ffffffffffffff90 = CONCAT44(uVar15,auStackX_8[0]);
          in_stack_ffffffffffffff88 = CONCAT44(uVar14,0x605);
          FUN_18057a4b0(uVar7,4,&UNK_1807d6208,&UNK_1807d60d8,in_stack_ffffffffffffff88,
                        in_stack_ffffffffffffff90);
        }
      }
      if ((lStack_48 != 0) || (lStack_38 != 0)) {
        puVar5 = (undefined8 *)*param_2;
        cVar6 = *(char *)((longlong)puVar5[1] + 0x19);
        puVar11 = puVar5;
        puVar10 = (undefined8 *)puVar5[1];
        while (cVar6 == '\0') {
          if (*(int *)(puVar10 + 4) < (int)auStackX_8[0]) {
            puVar9 = (undefined8 *)puVar10[2];
            puVar10 = puVar11;
          }
          else {
            puVar9 = (undefined8 *)*puVar10;
          }
          puVar11 = puVar10;
          puVar10 = puVar9;
          cVar6 = *(char *)((longlong)puVar9 + 0x19);
        }
        if ((puVar11 == puVar5) || ((int)auStackX_8[0] < *(int *)(puVar11 + 4))) {
          puStackX_18 = auStackX_8;
          in_stack_ffffffffffffff88 = FUN_1805a30b0(param_2,auStackX_8[0],&puStackX_18);
          FUN_1805a3150(param_2,&puStackX_20,puVar11,in_stack_ffffffffffffff88 + 0x20,
                        in_stack_ffffffffffffff88);
          puVar11 = puStackX_20;
        }
        if ((longlong **)(puVar11 + 5) != &plStack_50) {
          FUN_1805a2030(puVar11 + 5);
        }
        if ((longlong **)(puVar11 + 7) != &plStack_40) {
          FUN_1805a2030();
        }
        goto code_r0x0001805d7e7f;
      }
      plVar8 = (longlong *)*plStack_40;
      *plStack_40 = (longlong)plStack_40;
      plStack_40[1] = (longlong)plStack_40;
      lStack_38 = 0;
      if (plVar8 != plStack_40) {
        do {
          plVar8 = (longlong *)*plVar8;
          __3_YAXPEAX_Z();
        } while (plVar8 != plStack_40);
      }
      __3_YAXPEAX_Z(plStack_40);
      plVar8 = (longlong *)*plStack_50;
      *plStack_50 = (longlong)plStack_50;
      plStack_50[1] = (longlong)plStack_50;
      lStack_48 = 0;
      if (plVar8 != plStack_50) {
        do {
          plVar8 = (longlong *)*plVar8;
          __3_YAXPEAX_Z();
        } while (plVar8 != plStack_50);
      }
    }
    uVar14 = __3_YAXPEAX_Z(plStack_50);
    puVar12 = (undefined8 *)*puVar12;
  } while( true );
}

