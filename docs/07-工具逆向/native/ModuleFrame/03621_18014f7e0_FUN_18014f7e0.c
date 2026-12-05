
undefined2
FUN_18014f7e0(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined2 uVar1;
  undefined8 uVar2;
  longlong *plVar3;
  undefined8 *puVar4;
  undefined8 local_res10;
  longlong *local_res18 [2];
  
  local_res10 = param_1;
  uVar2 = FUN_18001c900(&local_res10,local_res18,param_3,param_4,0xfffffffffffffffe);
  plVar3 = (longlong *)FUN_18014f6e0(uVar2);
  uVar1 = (**(code **)(*plVar3 + 0x20))(plVar3);
  if (local_res18[0] != (longlong *)0x0) {
    puVar4 = (undefined8 *)(**(code **)(*local_res18[0] + 0x10))();
    if (puVar4 != (undefined8 *)0x0) {
      (**(code **)*puVar4)(puVar4,1);
    }
  }
  return uVar1;
}

