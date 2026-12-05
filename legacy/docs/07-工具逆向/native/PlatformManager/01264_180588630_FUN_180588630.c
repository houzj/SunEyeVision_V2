
undefined1
FUN_180588630(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined1 uVar1;
  undefined8 uVar2;
  longlong *plVar3;
  undefined8 *puVar4;
  undefined8 uStackX_10;
  longlong *aplStackX_18 [2];
  
  uStackX_10 = param_1;
  uVar2 = FUN_1805842d0(&uStackX_10,aplStackX_18,param_3,param_4,0xfffffffffffffffe);
  plVar3 = (longlong *)FUN_1805837a0(uVar2);
  uVar1 = (**(code **)(*plVar3 + 0x20))(plVar3);
  if (aplStackX_18[0] != (longlong *)0x0) {
    puVar4 = (undefined8 *)(**(code **)(*aplStackX_18[0] + 0x10))();
    if (puVar4 != (undefined8 *)0x0) {
      (**(code **)*puVar4)(puVar4,1);
    }
  }
  return uVar1;
}

