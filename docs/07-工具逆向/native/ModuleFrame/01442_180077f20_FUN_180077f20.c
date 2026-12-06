
void FUN_180077f20(undefined8 *param_1)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  
  uVar2 = param_1[1];
  puVar1 = (undefined8 *)param_1[2];
  *puVar1 = *param_1;
  puVar1[1] = uVar2;
  return;
}

