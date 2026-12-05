
int FUN_1800071b4(undefined8 *param_1,undefined8 param_2,undefined8 param_3)

{
  int iVar1;
  undefined8 *puVar2;
  undefined8 in_stack_ffffffffffffffb8;
  undefined4 uVar3;
  
  uVar3 = (undefined4)((ulonglong)in_stack_ffffffffffffffb8 >> 0x20);
  puVar2 = (undefined8 *)FUN_180008c98();
  iVar1 = FUN_180008778(*param_1,param_1[4],puVar2,param_1[2],CONCAT44(uVar3,1));
  if (iVar1 == 0) {
    iVar1 = FUN_180005ba4(param_2,param_3,2,1,*puVar2,2,1,puVar2[1],0,0,0);
  }
  FUN_180008ce4(puVar2);
  return iVar1;
}

