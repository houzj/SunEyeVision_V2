
undefined8 FUN_1805f5ac0(undefined8 param_1,longlong *param_2,undefined8 *param_3)

{
  int *piVar1;
  longlong *plVar2;
  int iVar3;
  undefined8 *puVar4;
  longlong lVar5;
  char cVar6;
  undefined8 uVar7;
  longlong *plVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  undefined8 *puVar11;
  longlong *plVar12;
  longlong *plVar13;
  longlong *plVar14;
  undefined4 uVar15;
  uint auStackX_20 [2];
  longlong in_stack_ffffffffffffff68;
  undefined8 in_stack_ffffffffffffff70;
  undefined4 uVar16;
  uint *puStack_88;
  undefined8 *puStack_80;
  undefined8 uStack_78;
  longlong *plStack_70;
  longlong lStack_68;
  longlong *plStack_60;
  undefined8 uStack_58;
  longlong *plStack_50;
  longlong lStack_48;
  longlong *plStack_40;
  longlong lStack_38;
  
  uStack_78 = 0xfffffffffffffffe;
  uStack_58 = 0;
  plStack_60 = (longlong *)FUN_18058c5d0(param_1,0,0);
  uVar15 = FUN_1805dd720(param_1,&plStack_60);
  plVar14 = plStack_60;
  uVar16 = (undefined4)((ulonglong)in_stack_ffffffffffffff68 >> 0x20);
  auStackX_20[0] = 0xffffffff;
  plVar12 = (longlong *)*plStack_60;
  do {
    if (plVar12 == plVar14) {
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
      plVar12 = plRam0000000180879370;
      lVar5 = lRam0000000180879368;
      if (plRam0000000180879370 != (longlong *)0x0) {
        LOCK();
        *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
        UNLOCK();
        plVar14 = plStack_60;
      }
      if (lVar5 == 0) {
        if (plVar12 != (longlong *)0x0) {
          LOCK();
          plVar8 = plVar12 + 1;
          *(int *)plVar8 = (int)*plVar8 + -1;
          UNLOCK();
          plVar14 = plStack_60;
          if ((int)*plVar8 == 0) {
            (**(code **)*plVar12)(plVar12);
            LOCK();
            piVar1 = (int *)((longlong)plVar12 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            plVar14 = plStack_60;
            if (*piVar1 == 0) {
              (**(code **)(*plVar12 + 8))(plVar12);
              plVar14 = plStack_60;
            }
          }
        }
      }
      else {
        iVar3 = *(int *)(lVar5 + 0x40);
        if (plVar12 != (longlong *)0x0) {
          LOCK();
          plVar14 = plVar12 + 1;
          *(int *)plVar14 = (int)*plVar14 + -1;
          UNLOCK();
          if ((int)*plVar14 == 0) {
            (**(code **)*plVar12)(plVar12);
            LOCK();
            piVar1 = (int *)((longlong)plVar12 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (*piVar1 == 0) {
              (**(code **)(*plVar12 + 8))(plVar12);
            }
          }
        }
        plVar14 = plStack_60;
        if (iVar3 < 1) {
          lVar5 = param_2[1];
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
          FUN_18057a4b0(0x180879360,0,&UNK_1807d61a0,&UNK_1807dbbd8,CONCAT44(uVar16,0x24ff),lVar5);
          plVar14 = plStack_60;
        }
      }
      plStack_70 = (longlong *)0x0;
      lStack_68 = 0;
      plVar8 = (longlong *)FUN_1805a1950(&plStack_70,0,0);
      plStack_70 = plVar8;
      for (plVar12 = (longlong *)*plVar14; plVar12 != plVar14; plVar12 = (longlong *)*plVar12) {
        if (plVar12[2] != 0) {
          plVar13 = (longlong *)*plVar8;
          *plVar8 = (longlong)plVar8;
          plStack_70[1] = (longlong)plStack_70;
          lStack_68 = 0;
          if (plVar13 != plStack_70) {
            do {
              plVar8 = (longlong *)*plVar13;
              if (0xf < (ulonglong)plVar13[5]) {
                __3_YAXPEAX_Z(plVar13[2]);
              }
              plVar13[5] = 0xf;
              plVar13[4] = 0;
              *(undefined1 *)(plVar13 + 2) = 0;
              __3_YAXPEAX_Z(plVar13);
              plVar13 = plVar8;
            } while (plVar8 != plStack_70);
          }
          (**(code **)(*(longlong *)plVar12[2] + 0xa8))((longlong *)plVar12[2],&plStack_70);
          plVar8 = plStack_70;
          if (lStack_68 != 0) {
            FUN_1805a2a90(param_3,*param_3,*plStack_70);
            plVar8 = plStack_70;
          }
        }
      }
      plVar12 = (longlong *)*plVar8;
      *plVar8 = (longlong)plVar8;
      plStack_70[1] = (longlong)plStack_70;
      lStack_68 = 0;
      if (plVar12 != plStack_70) {
        do {
          plVar8 = (longlong *)*plVar12;
          if (0xf < (ulonglong)plVar12[5]) {
            __3_YAXPEAX_Z(plVar12[2]);
          }
          plVar12[5] = 0xf;
          plVar12[4] = 0;
          *(undefined1 *)(plVar12 + 2) = 0;
          __3_YAXPEAX_Z(plVar12);
          plVar12 = plVar8;
        } while (plVar8 != plStack_70);
      }
      __3_YAXPEAX_Z();
      plVar12 = (longlong *)*plVar14;
      *plVar14 = (longlong)plVar14;
      plVar14[1] = (longlong)plVar14;
      if (plVar12 != plVar14) {
        do {
          plVar8 = (longlong *)*plVar12;
          plVar13 = (longlong *)plVar12[3];
          if (plVar13 != (longlong *)0x0) {
            LOCK();
            plVar2 = plVar13 + 1;
            *(int *)plVar2 = (int)*plVar2 + -1;
            UNLOCK();
            plVar14 = plStack_60;
            if ((int)*plVar2 == 0) {
              (**(code **)*plVar13)(plVar13);
              LOCK();
              piVar1 = (int *)((longlong)plVar13 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              plVar14 = plStack_60;
              if (*piVar1 == 0) {
                (**(code **)(*plVar13 + 8))(plVar13);
                plVar14 = plStack_60;
              }
            }
          }
          __3_YAXPEAX_Z(plVar12);
          plVar12 = plVar8;
        } while (plVar8 != plVar14);
      }
      __3_YAXPEAX_Z(plVar14);
      return 0;
    }
    plStack_50 = (longlong *)0x0;
    lStack_48 = 0;
    plStack_50 = (longlong *)FUN_1805a18b0(uVar15,0,0);
    plStack_40 = (longlong *)0x0;
    lStack_38 = 0;
    plStack_40 = (longlong *)FUN_1805a18b0();
    plVar8 = (longlong *)plVar12[2];
    if (plVar8 == (longlong *)0x0) {
      cVar6 = FUN_18057a5b0(4);
      uVar15 = (undefined4)((ulonglong)in_stack_ffffffffffffff68 >> 0x20);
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
        in_stack_ffffffffffffff68 = CONCAT44(uVar15,0x24fb);
        FUN_18057a4b0(0x180879360,4,&UNK_1807dbba8,&UNK_1807dbbd8,in_stack_ffffffffffffff68);
      }
code_r0x0001805f5da6:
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
code_r0x0001805f5e17:
      uVar15 = __3_YAXPEAX_Z(plStack_50);
    }
    else {
      (**(code **)(*plVar8 + 0xd8))(plVar8,&plStack_50);
      (**(code **)(*(longlong *)plVar12[2] + 0xe0))((longlong *)plVar12[2],&plStack_40);
      auStackX_20[0] = (**(code **)(*(longlong *)plVar12[2] + 0x58))();
      if (0x7fffffff < auStackX_20[0]) {
        cVar6 = FUN_18057a5b0(4);
        uVar15 = (undefined4)((ulonglong)in_stack_ffffffffffffff68 >> 0x20);
        uVar16 = (undefined4)((ulonglong)in_stack_ffffffffffffff70 >> 0x20);
        if (cVar6 != '\0') {
          uVar7 = FUN_18057a310();
          in_stack_ffffffffffffff70 = CONCAT44(uVar16,auStackX_20[0]);
          in_stack_ffffffffffffff68 = CONCAT44(uVar15,0x24f0);
          FUN_18057a4b0(uVar7,4,&UNK_1807d6208,&UNK_1807dbbd8,in_stack_ffffffffffffff68,
                        in_stack_ffffffffffffff70);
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
        goto code_r0x0001805f5e17;
      }
      if ((lStack_48 != 0) || (lStack_38 != 0)) {
        puVar4 = (undefined8 *)*param_2;
        cVar6 = *(char *)((longlong)puVar4[1] + 0x19);
        puVar11 = puVar4;
        puVar10 = (undefined8 *)puVar4[1];
        while (cVar6 == '\0') {
          if (*(int *)(puVar10 + 4) < (int)auStackX_20[0]) {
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
        if ((puVar11 == puVar4) || ((int)auStackX_20[0] < *(int *)(puVar11 + 4))) {
          puStack_88 = auStackX_20;
          in_stack_ffffffffffffff68 = FUN_1805a30b0(param_2,auStackX_20[0],&puStack_88);
          FUN_1805a3150(param_2,&puStack_80,puVar11,in_stack_ffffffffffffff68 + 0x20,
                        in_stack_ffffffffffffff68);
          puVar11 = puStack_80;
        }
        if ((longlong **)(puVar11 + 5) != &plStack_50) {
          FUN_1805a2030(puVar11 + 5);
        }
        if ((longlong **)(puVar11 + 7) != &plStack_40) {
          FUN_1805a2030();
        }
        goto code_r0x0001805f5da6;
      }
      uVar15 = FUN_18059dc80(&plStack_50);
    }
    uVar16 = (undefined4)((ulonglong)in_stack_ffffffffffffff68 >> 0x20);
    plVar12 = (longlong *)*plVar12;
  } while( true );
}

