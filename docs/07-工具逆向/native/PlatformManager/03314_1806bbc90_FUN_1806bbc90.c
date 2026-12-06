
undefined1 *
FUN_1806bbc90(longlong *param_1,undefined1 *param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 uVar1;
  longlong *plVar2;
  undefined1 auStack_20 [24];
  
  plVar2 = (longlong *)(**(code **)(*param_1 + 0xb0))(param_1,auStack_20,param_3,param_4,0);
  uVar1 = *(undefined8 *)(*plVar2 + 8);
  *(undefined8 *)(param_2 + 0x18) = 0xf;
  *(undefined8 *)(param_2 + 0x10) = 0;
  *param_2 = 0;
  FUN_180577f30(param_2,uVar1,0,0xffffffffffffffff);
  return param_2;
}

