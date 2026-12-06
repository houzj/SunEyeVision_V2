
undefined4 FUN_180129a00(undefined8 param_1,int *param_2,longlong param_3,undefined8 param_4)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  longlong *plVar4;
  undefined4 uVar5;
  undefined8 uVar6;
  undefined8 uVar7;
  longlong local_20;
  longlong *local_18;
  
  uVar7 = 0xfffffffffffffffe;
  if ((param_2 == (int *)0x0) || (param_3 == 0)) {
    uVar5 = 0xe0000001;
  }
  else {
    if ((DAT_1802b3ac8 & 1) == 0) {
      DAT_1802b3ac8 = DAT_1802b3ac8 | 1;
      FUN_1800b5450();
      atexit((_func_5014 *)&LAB_180202e80);
    }
    iVar3 = *param_2;
    if (iVar3 == -1) {
      uVar5 = 0xe0000006;
    }
    else {
      uVar6 = FUN_18008e6f0();
      FUN_18010aa90(uVar6,&local_20,iVar3,param_4,uVar7);
      if (local_20 == 0) {
        uVar5 = 0xe0000302;
      }
      else {
        FUN_18008e6b0();
        uVar5 = FUN_180045780();
      }
      plVar4 = local_18;
      if (local_18 != (longlong *)0x0) {
        LOCK();
        plVar1 = local_18 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*local_18)(local_18);
          LOCK();
          piVar2 = (int *)((longlong)plVar4 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*local_18 + 8))();
          }
        }
      }
    }
  }
  return uVar5;
}

