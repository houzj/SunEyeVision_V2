
void FUN_1806f6240(longlong param_1,undefined8 param_2,undefined8 param_3)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  
  puVar1 = (undefined8 *)FUN_1806f62a0(param_1,0,0x18);
  *puVar1 = param_2;
  puVar1[1] = param_3;
  uVar2 = func_0x000180702140(param_1 + 0x18,puVar1);
  puVar1[2] = uVar2;
  return;
}

