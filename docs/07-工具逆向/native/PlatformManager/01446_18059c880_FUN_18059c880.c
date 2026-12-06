
undefined4 FUN_18059c880(undefined8 param_1,undefined8 param_2,undefined8 param_3,longlong *param_4)

{
  int *piVar1;
  longlong *plVar2;
  longlong *plVar3;
  longlong *plVar4;
  char cVar5;
  undefined8 *puVar6;
  undefined8 *puVar7;
  longlong *plVar8;
  undefined8 *puVar9;
  longlong lVar10;
  undefined4 extraout_XMM0_Da;
  undefined4 uVar11;
  longlong *plStackX_20;
  longlong in_stack_ffffffffffffff38;
  undefined4 uVar12;
  undefined8 *puStack_b8;
  undefined8 uStack_b0;
  longlong lStack_a8;
  longlong *plStack_a0;
  undefined8 *apuStack_98 [2];
  longlong *plStack_88;
  undefined1 auStack_80 [16];
  undefined8 uStack_70;
  undefined8 uStack_68;
  undefined1 auStack_60 [16];
  undefined8 uStack_50;
  undefined8 uStack_48;
  undefined8 uStack_40;
  
  uStack_40 = 0xfffffffffffffffe;
  puStack_b8 = (undefined8 *)0x0;
  uStack_b0 = 0;
  puStack_b8 = (undefined8 *)FUN_1805a1d40();
  plVar8 = *(longlong **)*param_4;
  uVar11 = extraout_XMM0_Da;
  if (plVar8 != (longlong *)*param_4) {
    do {
      plVar3 = plVar8 + 4;
      if ((uRam000000018087957c & 1) == 0) {
        uRam000000018087957c = uRam000000018087957c | 1;
        FUN_1805d2e40();
        FUN_180745c88(&UNK_18075ec30);
      }
      uVar11 = FUN_1805d6520(0x180879580,&lStack_a8);
      lVar10 = lStack_a8;
      uVar12 = (undefined4)((ulonglong)in_stack_ffffffffffffff38 >> 0x20);
      if (lStack_a8 == 0) {
        cVar5 = FUN_18057a5b0(4);
        if (cVar5 != '\0') {
          if ((uRam00000001808793b0 & 1) == 0) {
            uRam00000001808793b0 = uRam00000001808793b0 | 1;
            uRam0000000180879360 = 1;
            uRam0000000180879368 = 0;
            uRam0000000180879370 = 0;
            uRam0000000180879378 = 0;
            uRam0000000180879380 = 0;
            uRam0000000180879388 = 0;
            uRam0000000180879390 = 0;
            uRam0000000180879398 = 0;
            uRam00000001808793a0 = 0;
            FUN_180745c88(&UNK_18075e4e0);
          }
          FUN_18057a4b0(0x180879360,4,&UNK_1807cd220,&UNK_1807cd1c8,CONCAT44(uVar12,0x357),
                        (int)plVar8[5]);
        }
        plVar8 = plStack_a0;
        if (plStack_a0 != (longlong *)0x0) {
          LOCK();
          plVar3 = plStack_a0 + 1;
          *(int *)plVar3 = (int)*plVar3 + -1;
          UNLOCK();
          if ((int)*plVar3 == 0) {
            (**(code **)*plStack_a0)(plStack_a0);
            LOCK();
            piVar1 = (int *)((longlong)plVar8 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (*piVar1 == 0) {
              (**(code **)(*plStack_a0 + 8))();
            }
          }
        }
        uVar11 = 0xe0000302;
        goto code_r0x00018059cba4;
      }
      puVar9 = puStack_b8;
      if (*(char *)((longlong)puStack_b8[1] + 0x19) == '\0') {
        puVar6 = (undefined8 *)puStack_b8[1];
        do {
          if (*(int *)(puVar6 + 4) < (int)*plVar3) {
            puVar7 = (undefined8 *)puVar6[2];
          }
          else {
            puVar7 = (undefined8 *)*puVar6;
            puVar9 = puVar6;
          }
          puVar6 = puVar7;
        } while (*(char *)((longlong)puVar7 + 0x19) == '\0');
      }
      if ((puVar9 == puStack_b8) || ((int)*plVar3 < *(int *)(puVar9 + 4))) {
        plStackX_20 = plVar3;
        in_stack_ffffffffffffff38 = FUN_1805a2dc0(&puStack_b8,puStack_b8,&plStackX_20);
        uVar11 = FUN_1805a2e00(&puStack_b8,apuStack_98,puVar9,in_stack_ffffffffffffff38 + 0x20,
                               in_stack_ffffffffffffff38);
        puVar9 = apuStack_98[0];
      }
      if (plStack_a0 != (longlong *)0x0) {
        LOCK();
        *(int *)(plStack_a0 + 1) = (int)plStack_a0[1] + 1;
        UNLOCK();
        lVar10 = lStack_a8;
      }
      plVar3 = (longlong *)puVar9[6];
      puVar9[6] = plStack_a0;
      puVar9[5] = lVar10;
      plStack_88 = plVar3;
      if (plVar3 != (longlong *)0x0) {
        LOCK();
        plVar4 = plVar3 + 1;
        *(int *)plVar4 = (int)*plVar4 + -1;
        UNLOCK();
        if ((int)*plVar4 == 0) {
          uVar11 = (**(code **)*plVar3)(plVar3);
          LOCK();
          piVar1 = (int *)((longlong)plVar3 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            uVar11 = (**(code **)(*plStack_88 + 8))();
          }
        }
      }
      plVar3 = plStack_a0;
      if (plStack_a0 != (longlong *)0x0) {
        LOCK();
        plVar4 = plStack_a0 + 1;
        *(int *)plVar4 = (int)*plVar4 + -1;
        UNLOCK();
        if ((int)*plVar4 == 0) {
          uVar11 = (**(code **)*plStack_a0)(plStack_a0);
          LOCK();
          piVar1 = (int *)((longlong)plVar3 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            uVar11 = (**(code **)(*plStack_a0 + 8))();
          }
        }
      }
      if (*(char *)((longlong)plVar8 + 0x19) == '\0') {
        plVar3 = (longlong *)plVar8[2];
        if (*(char *)((longlong)plVar3 + 0x19) == '\0') {
          cVar5 = *(char *)(*plVar3 + 0x19);
          plVar8 = plVar3;
          plVar3 = (longlong *)*plVar3;
          while (cVar5 == '\0') {
            cVar5 = *(char *)(*plVar3 + 0x19);
            plVar8 = plVar3;
            plVar3 = (longlong *)*plVar3;
          }
        }
        else {
          cVar5 = *(char *)(plVar8[1] + 0x19);
          plVar4 = (longlong *)plVar8[1];
          plVar3 = plVar8;
          while ((plVar8 = plVar4, cVar5 == '\0' && (plVar3 == (longlong *)plVar8[2]))) {
            cVar5 = *(char *)(plVar8[1] + 0x19);
            plVar4 = (longlong *)plVar8[1];
            plVar3 = plVar8;
          }
        }
      }
    } while (plVar8 != (longlong *)*param_4);
  }
  cVar5 = FUN_180595170(uVar11,param_3);
  if (cVar5 == '\0') {
    uStack_48 = 0xf;
    uStack_50 = 0;
    auStack_60[0] = 0;
    FUN_180577f30(auStack_60,param_2,0,0xffffffffffffffff);
    uVar11 = FUN_18059c4f0(param_1,auStack_60,&puStack_b8);
  }
  else {
    uStack_68 = 0xf;
    uStack_70 = 0;
    auStack_80[0] = 0;
    FUN_180577f30(auStack_80,param_2,0,0xffffffffffffffff);
    uVar11 = FUN_18059bf40(param_1,auStack_80,&puStack_b8);
  }
code_r0x00018059cba4:
  cVar5 = *(char *)((longlong)puStack_b8[1] + 0x19);
  plVar8 = (longlong *)puStack_b8[1];
  while (cVar5 == '\0') {
    FUN_1805a19a0(&puStack_b8,plVar8[2]);
    plVar3 = (longlong *)*plVar8;
    plVar4 = (longlong *)plVar8[6];
    if (plVar4 != (longlong *)0x0) {
      LOCK();
      plVar2 = plVar4 + 1;
      *(int *)plVar2 = (int)*plVar2 + -1;
      UNLOCK();
      if ((int)*plVar2 == 0) {
        (**(code **)*plVar4)(plVar4);
        LOCK();
        piVar1 = (int *)((longlong)plVar4 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*plVar4 + 8))(plVar4);
        }
      }
    }
    __3_YAXPEAX_Z(plVar8);
    plVar8 = plVar3;
    cVar5 = *(char *)((longlong)plVar3 + 0x19);
  }
  puStack_b8[1] = puStack_b8;
  *puStack_b8 = puStack_b8;
  puStack_b8[2] = puStack_b8;
  uStack_b0 = 0;
  __3_YAXPEAX_Z(puStack_b8);
  return uVar11;
}

