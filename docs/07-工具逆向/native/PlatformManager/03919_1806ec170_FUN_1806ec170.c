
void FUN_1806ec170(longlong *param_1,longlong *param_2,longlong *param_3,undefined8 param_4)

{
  longlong lVar1;
  longlong lVar2;
  undefined8 uVar3;
  longlong *plVar4;
  
  if (param_3 != (longlong *)0x0) {
    lVar1 = (**(code **)(*param_2 + 0x20))(param_2);
    lVar2 = (**(code **)(*param_3 + 0x20))(param_3);
    if (lVar2 != lVar1) {
      lVar1 = (**(code **)(*param_3 + 0x20))(param_3);
      if ((lVar1 != 0) || (lVar1 = (**(code **)(*param_2 + 0x20))(param_2), lVar1 == 0)) {
        plVar4 = (longlong *)(**(code **)(*param_1 + 0x130))(param_1,param_2,param_4,0);
        (**(code **)(*plVar4 + 0x80))(plVar4,param_3);
        return;
      }
      uVar3 = (**(code **)(*param_2 + 0x20))(param_2);
      func_0x0001805783e0(uVar3,param_3);
    }
  }
  FUN_1806ef3d0(param_1,param_2,param_3,param_4);
  return;
}

