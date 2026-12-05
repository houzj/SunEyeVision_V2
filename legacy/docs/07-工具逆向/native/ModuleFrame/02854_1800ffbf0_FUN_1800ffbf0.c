
undefined8 *
FUN_1800ffbf0(undefined8 *param_1,undefined8 param_2,undefined8 param_3,longlong *param_4,
             longlong *param_5)

{
  longlong *plVar1;
  undefined8 uVar2;
  undefined8 *puVar3;
  
  *param_1 = param_3;
  param_1[1] = param_2;
  puVar3 = param_1 + 2;
  param_1[5] = 0;
  plVar1 = (longlong *)param_4[3];
  if (plVar1 == (longlong *)0x0) {
    param_1[5] = 0;
  }
  else {
    if (plVar1 != param_4) {
      puVar3 = (undefined8 *)0x0;
    }
    uVar2 = (**(code **)*plVar1)(plVar1,puVar3,param_3,param_4,0xfffffffffffffffe);
    param_1[5] = uVar2;
  }
  puVar3 = param_1 + 6;
  param_1[9] = 0;
  plVar1 = (longlong *)param_5[3];
  if (plVar1 == (longlong *)0x0) {
    param_1[9] = 0;
  }
  else {
    if (plVar1 != param_5) {
      puVar3 = (undefined8 *)0x0;
    }
    uVar2 = (**(code **)*plVar1)(plVar1,puVar3);
    param_1[9] = uVar2;
  }
  *(undefined1 *)(param_1 + 10) = 1;
  if ((longlong *)param_1[5] != (longlong *)0x0) {
    (**(code **)(*(longlong *)param_1[5] + 0x10))();
    plVar1 = (longlong *)param_4[3];
    if (plVar1 != (longlong *)0x0) {
      (**(code **)(*plVar1 + 0x20))(plVar1,plVar1 != param_4);
      param_4[3] = 0;
    }
    plVar1 = (longlong *)param_4[3];
    if (plVar1 != (longlong *)0x0) {
      (**(code **)(*plVar1 + 0x20))(plVar1,plVar1 != param_4);
      param_4[3] = 0;
    }
    plVar1 = (longlong *)param_5[3];
    if (plVar1 != (longlong *)0x0) {
      (**(code **)(*plVar1 + 0x20))(plVar1,plVar1 != param_5);
      param_5[3] = 0;
    }
    plVar1 = (longlong *)param_5[3];
    if (plVar1 != (longlong *)0x0) {
      (**(code **)(*plVar1 + 0x20))(plVar1,plVar1 != param_5);
      param_5[3] = 0;
    }
    return param_1;
  }
                    /* WARNING: Subroutine does not return */
  std::_Xbad_function_call();
}

