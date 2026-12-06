
undefined8 *
FUN_1800abf10(undefined8 *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  undefined4 uVar4;
  undefined4 extraout_XMM0_Da;
  undefined4 extraout_XMM0_Da_00;
  undefined4 extraout_XMM0_Da_01;
  undefined8 uVar5;
  undefined8 local_20;
  longlong *plStack_18;
  
  uVar5 = 0xfffffffffffffffe;
  FUN_18001dc50();
  *param_1 = CLoopNode::vftable;
  *(undefined4 *)(param_1 + 0x25) = 0;
  param_1[0x26] = 0;
  param_1[0x27] = 0;
  param_1[0x2b] = 0xf;
  param_1[0x2a] = 0;
  *(undefined1 *)(param_1 + 0x28) = 0;
  uVar4 = FUN_180006300(param_1 + 0x28,&DAT_18021cf35,0,param_4,uVar5);
  param_1[0x2c] = 0;
  param_1[0x2d] = 0;
  param_1[0x2e] = 0;
  param_1[0x2f] = 0;
  uVar5 = FUN_18001f150(uVar4,0,0);
  param_1[0x2e] = uVar5;
  param_1[0x30] = 0;
  param_1[0x31] = 0;
  uVar5 = FUN_18001f150(extraout_XMM0_Da,0,0);
  param_1[0x30] = uVar5;
  param_1[0x32] = 0;
  param_1[0x33] = 0;
  uVar5 = FUN_18001f150(extraout_XMM0_Da_00,0,0);
  param_1[0x32] = uVar5;
  param_1[0x34] = 0;
  param_1[0x35] = 0;
  uVar5 = FUN_18001f150(extraout_XMM0_Da_01,0,0);
  param_1[0x34] = uVar5;
  *(undefined4 *)(param_1 + 0x36) = 1;
  *(undefined4 *)((longlong)param_1 + 0x1b4) = 1;
  *(undefined1 *)(param_1 + 0x37) = 0;
  local_20 = 0;
  plStack_18 = (longlong *)0x0;
  FUN_18001d870(param_1 + 0x26,&local_20);
  plVar3 = plStack_18;
  if (plStack_18 != (longlong *)0x0) {
    LOCK();
    plVar1 = plStack_18 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*plStack_18)(plStack_18);
      LOCK();
      piVar2 = (int *)((longlong)plVar3 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plStack_18 + 8))();
      }
    }
  }
  *(undefined4 *)(param_1 + 6) = 4;
  return param_1;
}

