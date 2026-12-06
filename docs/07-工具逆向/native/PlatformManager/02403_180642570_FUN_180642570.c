
/* WARNING: Removing unreachable block (ram,0x000180642617) */
/* WARNING: Removing unreachable block (ram,0x00018064261d) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180642570(undefined8 *param_1,undefined8 *param_2,undefined8 *param_3,undefined8 *param_4,
                  undefined4 param_5)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  undefined8 uVar4;
  undefined1 auStack_f8 [32];
  undefined4 uStack_d8;
  undefined8 uStack_c8;
  undefined8 uStack_c0;
  undefined8 *puStack_b8;
  undefined8 **ppuStack_b0;
  undefined8 uStack_a8;
  longlong lStack_a0;
  undefined8 *puStack_98;
  undefined8 *puStack_90;
  undefined8 uStack_88;
  undefined8 *puStack_80;
  undefined1 auStack_78 [32];
  undefined8 *puStack_58;
  ulonglong uStack_50;
  
  uStack_88 = 0xfffffffffffffffe;
  uStack_50 = _DAT_1808559e0 ^ (ulonglong)auStack_f8;
  uStack_c8 = 0;
  uStack_c0 = 0;
  if (&uStack_c8 != param_3) {
    uStack_c0 = param_3[1];
    param_3[1] = 0;
    uStack_c8 = *param_3;
    *param_3 = 0;
  }
  lStack_a0 = param_4[1];
  uStack_a8 = *param_4;
  if (lStack_a0 != 0) {
    LOCK();
    *(int *)(lStack_a0 + 0xc) = *(int *)(lStack_a0 + 0xc) + 1;
    UNLOCK();
  }
  puStack_b8 = &uStack_c8;
  ppuStack_b0 = &puStack_b8;
  puStack_98 = param_4;
  puStack_90 = param_1;
  puStack_80 = param_3;
  puStack_58 = param_2;
  uVar4 = FUN_180581460(auStack_78,param_2);
  uStack_d8 = param_5;
  FUN_180642400(param_1,uVar4,&puStack_b8,&uStack_a8);
  FUN_180745f44(&uStack_c8,0x10,1,FUN_1805819f0);
  *param_1 = &UNK_1807e44a0;
  if (0xf < (ulonglong)param_2[3]) {
    __3_YAXPEAX_Z(*param_2);
  }
  param_2[3] = 0xf;
  param_2[2] = 0;
  *(undefined1 *)param_2 = 0;
  plVar3 = (longlong *)param_3[1];
  if (plVar3 != (longlong *)0x0) {
    LOCK();
    plVar1 = plVar3 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*plVar3)(plVar3);
      LOCK();
      piVar2 = (int *)((longlong)plVar3 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plVar3 + 8))(plVar3);
      }
    }
  }
  plVar3 = (longlong *)param_4[1];
  if (plVar3 != (longlong *)0x0) {
    LOCK();
    piVar2 = (int *)((longlong)plVar3 + 0xc);
    *piVar2 = *piVar2 + -1;
    UNLOCK();
    if (*piVar2 == 0) {
      (**(code **)(*plVar3 + 8))();
    }
  }
  FUN_180745b60(uStack_50 ^ (ulonglong)auStack_f8);
  return;
}

