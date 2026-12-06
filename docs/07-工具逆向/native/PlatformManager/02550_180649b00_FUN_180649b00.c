
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180649b00(undefined8 *param_1,undefined8 *param_2,undefined8 param_3,undefined8 param_4,
                  undefined8 *param_5,undefined4 param_6)

{
  int *piVar1;
  longlong lVar2;
  longlong *plVar3;
  undefined8 uVar4;
  undefined1 auStack_a8 [32];
  undefined8 *puStack_88;
  undefined8 uStack_80;
  undefined8 *puStack_78;
  undefined1 auStack_70 [32];
  undefined8 *puStack_50;
  ulonglong uStack_48;
  
  uStack_80 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_a8;
  puStack_78 = param_5;
  param_1[0xd] = 0;
  param_1[0xe] = 0;
  puStack_88 = param_1;
  puStack_50 = param_2;
  uVar4 = FUN_180581460(auStack_70);
  FUN_180649a40(param_1,uVar4,param_3,param_4);
  *param_1 = &UNK_1807e44a0;
  param_1[0xf] = 0;
  param_1[0x10] = 0;
  lVar2 = param_5[1];
  uVar4 = *param_5;
  if (lVar2 != 0) {
    LOCK();
    *(int *)(lVar2 + 0xc) = *(int *)(lVar2 + 0xc) + 1;
    UNLOCK();
  }
  plVar3 = (longlong *)param_1[0x10];
  if (plVar3 != (longlong *)0x0) {
    LOCK();
    piVar1 = (int *)((longlong)plVar3 + 0xc);
    *piVar1 = *piVar1 + -1;
    UNLOCK();
    if (*piVar1 == 0) {
      (**(code **)(*plVar3 + 8))();
    }
  }
  param_1[0x10] = lVar2;
  param_1[0xf] = uVar4;
  *(undefined4 *)(param_1 + 0x11) = param_6;
  if (0xf < (ulonglong)param_2[3]) {
    __3_YAXPEAX_Z(*param_2);
  }
  param_2[3] = 0xf;
  param_2[2] = 0;
  *(undefined1 *)param_2 = 0;
  plVar3 = (longlong *)param_5[1];
  if (plVar3 != (longlong *)0x0) {
    LOCK();
    piVar1 = (int *)((longlong)plVar3 + 0xc);
    *piVar1 = *piVar1 + -1;
    UNLOCK();
    if (*piVar1 == 0) {
      (**(code **)(*plVar3 + 8))();
    }
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_a8);
  return;
}

