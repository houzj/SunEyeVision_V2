
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180647f70(undefined8 *param_1,undefined8 *param_2,undefined8 param_3,undefined8 param_4,
                  undefined8 *param_5,undefined4 param_6)

{
  int *piVar1;
  longlong lVar2;
  undefined8 uVar3;
  longlong *plVar4;
  undefined8 *puVar5;
  undefined1 auStack_a8 [32];
  undefined8 uStack_88;
  undefined8 *puStack_80;
  undefined8 *puStack_78;
  undefined8 *puStack_70;
  undefined1 auStack_68 [32];
  undefined8 *puStack_48;
  ulonglong uStack_40;
  
  uStack_88 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_a8;
  puStack_70 = param_5;
  param_1[0xd] = 0;
  param_1[0xe] = 0;
  puStack_80 = param_1;
  puStack_48 = param_2;
  puVar5 = (undefined8 *)FUN_180581460(auStack_68);
  *param_1 = &UNK_1807e4608;
  puStack_78 = puVar5;
  FUN_180581460(param_1 + 1,puVar5);
  param_1[5] = 0;
  param_1[6] = 0;
  param_1[7] = 0;
  FUN_18064ad30(param_1 + 5,param_3,param_4);
  LOCK();
  *(undefined4 *)(param_1 + 8) = 2;
  UNLOCK();
  LOCK();
  *(undefined4 *)((longlong)param_1 + 0x44) = 6;
  UNLOCK();
  param_1[0xc] = 0;
  if (0xf < (ulonglong)puVar5[3]) {
    __3_YAXPEAX_Z(*puVar5);
  }
  puVar5[3] = 0xf;
  puVar5[2] = 0;
  *(undefined1 *)puVar5 = 0;
  *param_1 = &UNK_1807e44a0;
  param_1[0xf] = 0;
  param_1[0x10] = 0;
  lVar2 = param_5[1];
  uVar3 = *param_5;
  if (lVar2 != 0) {
    LOCK();
    *(int *)(lVar2 + 0xc) = *(int *)(lVar2 + 0xc) + 1;
    UNLOCK();
  }
  plVar4 = (longlong *)param_1[0x10];
  if (plVar4 != (longlong *)0x0) {
    LOCK();
    piVar1 = (int *)((longlong)plVar4 + 0xc);
    *piVar1 = *piVar1 + -1;
    UNLOCK();
    if (*piVar1 == 0) {
      (**(code **)(*plVar4 + 8))();
    }
  }
  param_1[0x10] = lVar2;
  param_1[0xf] = uVar3;
  *(undefined4 *)(param_1 + 0x11) = param_6;
  if (0xf < (ulonglong)param_2[3]) {
    __3_YAXPEAX_Z(*param_2);
  }
  param_2[3] = 0xf;
  param_2[2] = 0;
  *(undefined1 *)param_2 = 0;
  plVar4 = (longlong *)param_5[1];
  if (plVar4 != (longlong *)0x0) {
    LOCK();
    piVar1 = (int *)((longlong)plVar4 + 0xc);
    *piVar1 = *piVar1 + -1;
    UNLOCK();
    if (*piVar1 == 0) {
      (**(code **)(*plVar4 + 8))();
    }
  }
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_a8);
  return;
}

