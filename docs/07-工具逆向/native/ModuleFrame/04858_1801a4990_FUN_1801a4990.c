
void FUN_1801a4990(longlong param_1,undefined8 param_2,undefined8 param_3)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  
  puVar1 = (undefined8 *)FUN_1801a49f0(param_1,0,0x18);
  *puVar1 = param_2;
  puVar1[1] = param_3;
  uVar2 = FUN_1801b0840(param_1 + 0x18,puVar1);
  puVar1[2] = uVar2;
  return;
}

