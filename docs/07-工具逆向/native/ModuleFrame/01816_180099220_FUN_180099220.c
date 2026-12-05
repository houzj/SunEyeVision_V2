
undefined4
FUN_180099220(longlong param_1,undefined4 param_2,longlong param_3,undefined4 param_4,
             longlong param_5,undefined4 param_6,char param_7)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  undefined4 uVar4;
  longlong lVar5;
  longlong lVar6;
  undefined4 local_res10 [2];
  longlong local_28;
  longlong *local_20;
  
  local_res10[0] = param_2;
  if (param_7 != '\0') {
    lVar5 = FUN_18009aab0(param_1 + 0x18,local_res10);
    lVar6 = FUN_180007510(*(undefined8 *)(lVar5 + 0x18));
    FUN_18003fca0(lVar6,"bytearray");
    *(uint *)(lVar6 + 0x10) = *(uint *)(lVar6 + 0x10) | 1;
    lVar5 = *(longlong *)(lVar6 + 0x18);
    if (lVar5 == DAT_1802b15e8) {
      FUN_180001ac0(lVar6 + 0x18,param_3);
    }
    else if (lVar5 != param_3) {
      FUN_180006470(lVar5,param_3,0,0xffffffffffffffff);
    }
    lVar5 = FUN_180007330(lVar6);
    FUN_180093880(lVar5,param_5);
    *(uint *)(lVar5 + 0x10) = *(uint *)(lVar5 + 0x10) | 1;
    *(undefined4 *)(lVar5 + 0x20) = param_6;
  }
  FUN_1801e5810(&DAT_1802b2208);
  if ((DAT_1802b3b48 & 1) == 0) {
    DAT_1802b3b48 = DAT_1802b3b48 | 1;
    FUN_1800c92a0(&DAT_1802b3b50);
    atexit((_func_5014 *)&LAB_180202f20);
  }
  if (param_5 == 0) {
    uVar4 = 0xe0000001;
  }
  else {
    FUN_1800cb190(&DAT_1802b3b50,&local_28,local_res10[0]);
    plVar3 = local_20;
    if (local_28 == 0) {
      if (local_20 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_20 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*local_20)(local_20);
          LOCK();
          piVar2 = (int *)((longlong)plVar3 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*local_20 + 8))();
          }
        }
      }
      uVar4 = 0xe0000003;
    }
    else {
      uVar4 = FUN_1800f6090(local_28,param_3,param_4,param_5,param_6);
      plVar3 = local_20;
      if (local_20 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_20 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*local_20)(local_20);
          LOCK();
          piVar2 = (int *)((longlong)plVar3 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*local_20 + 8))();
          }
        }
      }
    }
  }
  FUN_1801e5770(&DAT_1802b2208);
  return uVar4;
}

