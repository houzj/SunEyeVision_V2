
/* WARNING: Removing unreachable block (ram,0x00018064246d) */
/* WARNING: Removing unreachable block (ram,0x000180642473) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180642400(undefined8 *param_1,undefined8 *param_2,undefined8 *param_3,undefined8 *param_4,
                  undefined4 param_5)

{
  int *piVar1;
  longlong *plVar2;
  undefined8 uVar3;
  undefined1 auStack_c8 [32];
  undefined8 *puStack_a8;
  undefined4 uStack_a0;
  undefined8 uStack_98;
  longlong lStack_90;
  undefined8 *puStack_88;
  undefined8 uStack_80;
  undefined1 auStack_78 [32];
  undefined8 *puStack_58;
  ulonglong uStack_50;
  
  uStack_80 = 0xfffffffffffffffe;
  uStack_50 = _DAT_1808559e0 ^ (ulonglong)auStack_c8;
  lStack_90 = param_4[1];
  uStack_98 = *param_4;
  if (lStack_90 != 0) {
    LOCK();
    *(int *)(lStack_90 + 0xc) = *(int *)(lStack_90 + 0xc) + 1;
    UNLOCK();
  }
  puStack_88 = param_4;
  puStack_58 = param_2;
  uVar3 = FUN_180581460(auStack_78,param_2);
  uStack_a0 = param_5;
  puStack_a8 = &uStack_98;
  FUN_180647f70(param_1,uVar3,*param_3,param_3[1]);
  *param_1 = &UNK_1807e44a0;
  if (0xf < (ulonglong)param_2[3]) {
    __3_YAXPEAX_Z(*param_2);
  }
  param_2[3] = 0xf;
  param_2[2] = 0;
  *(undefined1 *)param_2 = 0;
  plVar2 = (longlong *)param_4[1];
  if (plVar2 != (longlong *)0x0) {
    LOCK();
    piVar1 = (int *)((longlong)plVar2 + 0xc);
    *piVar1 = *piVar1 + -1;
    UNLOCK();
    if (*piVar1 == 0) {
      (**(code **)(*plVar2 + 8))();
    }
  }
  FUN_180745b60(uStack_50 ^ (ulonglong)auStack_c8);
  return;
}

