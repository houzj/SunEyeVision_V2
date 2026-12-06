
void FUN_1805f0ef0(longlong param_1,int param_2,undefined8 param_3,undefined8 param_4)

{
  longlong *plVar1;
  int *piVar2;
  undefined8 *puVar3;
  undefined8 uVar4;
  undefined8 uVar5;
  undefined1 auStack_20 [8];
  longlong *plStack_18;
  
  uVar5 = 0xfffffffffffffffe;
  if (param_2 - 0x18a88U < 4000) {
    if ((uRam0000000180879578 & 1) == 0) {
      uRam0000000180879578 = uRam0000000180879578 | 1;
      FUN_1805a6e80();
      FUN_180745c88(&UNK_18075e9f0);
    }
    puVar3 = (undefined8 *)FUN_1805a8080(0x180879460,auStack_20);
    uVar4 = (**(code **)(*(longlong *)*puVar3 + 0x60))();
    FUN_18069a790(uVar4,param_2,param_3,param_4,uVar5);
    if (plStack_18 != (longlong *)0x0) {
      LOCK();
      plVar1 = plStack_18 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plStack_18)(plStack_18);
        LOCK();
        piVar2 = (int *)((longlong)plStack_18 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plStack_18 + 8))(plStack_18);
        }
      }
    }
  }
  else {
    FUN_18069a790(param_1 + 0x7d490);
  }
  return;
}

